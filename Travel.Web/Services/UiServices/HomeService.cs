using MongoDB.Driver;
using System.Globalization;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.CategoryServices;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.UiServices
{
    
        public interface IHomeService
        {
            Task<HomeVm> GetAsync();
        }

        public class HomeService : IHomeService
        {
            
            private const string ReservationsCol = "Reservations";
            private const string CommentsCol = "Comments";
            private const string UsersCol = "Users";

            private readonly IMongoDatabase _db;
            private readonly ITourService _tours;
            private readonly ICategoryService _categories;
            private readonly IDestinationService _destinations;

            public HomeService(IMongoDatabase db, ITourService tours,
                ICategoryService categories, IDestinationService destinations)
            {
                _db = db;
                _tours = tours;
                _categories = categories;
                _destinations = destinations;
            }

            public async Task<HomeVm> GetAsync()
            {
                var cats = (await _categories.GetAllAsync()).Where(c => c.IsActive).ToList();
                var dests = (await _destinations.GetAllAsync()).Where(d => d.IsActive).ToList();
                var tours = (await _tours.GetAllAsync(new TourFilterDto { IsActive = true })).ToList();

                var catMap = cats.ToDictionary(c => c.Id, c => Pick(c.Name));
                var destMap = dests.ToDictionary(d => d.Id, d => Pick(d.Name));

                // tur başına rezervasyon sayısı (iptaller hariç)
                var resCounts = await _db.GetCollection<Reservation>(ReservationsCol).Aggregate()
                    .Match(r => r.Status != ReservationStatus.Cancelled)
                    .Group(r => r.TourId, g => new { TourId = g.Key, Count = g.Count() })
                    .ToListAsync();
                var resMap = resCounts.ToDictionary(x => x.TourId, x => x.Count);

                // tur başına ortalama puan ve yorum sayısı
                var ratings = await _db.GetCollection<Comment>(CommentsCol).Aggregate()
                    .Group(c => c.TourId, g => new { TourId = g.Key, Avg = g.Average(x => x.Rating), Count = g.Count() })
                    .ToListAsync();
                var ratingMap = ratings.ToDictionary(x => x.TourId, x => x);

                TourCardVm ToCard(ResultTour t)
                {
                    ratingMap.TryGetValue(t.Id, out var r);
                    return new TourCardVm
                    {
                        Id = t.Id,
                        Title = Pick(t.Title),
                        Category = t.CategoryId != null && catMap.TryGetValue(t.CategoryId, out var c) ? c : "",
                        Destination = t.DestinationId != null && destMap.TryGetValue(t.DestinationId, out var d) ? d : "",
                        Country = t.Country ?? "",
                        City = t.City ?? "",
                        DurationDays = t.DurationDays,
                        Price = t.Price,
                        CoverImageUrl = t.CoverImageUrl,
                        AvgRating = r == null ? 0 : Math.Round(r.Avg, 1),
                        RatingCount = r?.Count ?? 0
                    };
                }

                // Popüler turlar en çok rezervasyon alan 6 
                var popularTours = tours
                    .OrderByDescending(t => resMap.TryGetValue(t.Id, out var n) ? n : 0)
                    .Take(6).Select(ToCard).ToList();

                // Popüler destinasyonlar o destinasyondaki turların toplam rezervasyonu
                var tourCountByDest = tours.Where(t => t.DestinationId != null)
                    .GroupBy(t => t.DestinationId!).ToDictionary(g => g.Key, g => g.Count());
                var resByDest = tours.Where(t => t.DestinationId != null)
                    .GroupBy(t => t.DestinationId!)
                    .ToDictionary(g => g.Key, g => g.Sum(t => resMap.TryGetValue(t.Id, out var n) ? n : 0));

                var popularDests = dests
                    .OrderByDescending(d => resByDest.TryGetValue(d.Id, out var n) ? n : 0)
                    .ThenByDescending(d => tourCountByDest.TryGetValue(d.Id, out var n) ? n : 0)
                    .Take(4)
                    .Select((d, i) => new DestinationCardVm
                    {
                        Id = d.Id,
                        Name = destMap[d.Id],
                        ImageUrl = d.ImageUrl,
                        TourCount = tourCountByDest.TryGetValue(d.Id, out var n) ? n : 0,
                        Tall = i == 0
                    }).ToList();

                // Son yorumlar (4 ve 5 yıldız)
                var comments = await _db.GetCollection<Comment>(CommentsCol)
                    .Find(c => c.Rating >= 4)
                    .SortByDescending(c => c.CreatedAt)
                    .Limit(3).ToListAsync();

                var userIds = comments.Select(c => c.UserId).Distinct().ToList();
                var users = await _db.GetCollection<AppUser>(UsersCol)
                    .Find(u => userIds.Contains(u.Id)).ToListAsync();
                var userMap = users.ToDictionary(u => u.Id, u => u.FullName);
                var tourTitle = tours.ToDictionary(t => t.Id, t => Pick(t.Title));

                var userCount = await _db.GetCollection<AppUser>(UsersCol)
                    .CountDocumentsAsync(Builders<AppUser>.Filter.Empty);

                return new HomeVm
                {
                    TourCount = tours.Count,
                    DestinationCount = dests.Count,
                    UserCount = (int)userCount,
                    Destinations = dests.Select(d => new SelectOption(d.Id, destMap[d.Id])).ToList(),
                    Categories = cats.Select(c => new SelectOption(c.Id, catMap[c.Id])).ToList(),
                    PopularTours = popularTours,
                    PopularDestinations = popularDests,
                    LatestComments = comments.Select(c => new CommentItemVm
                    {
                        UserName = userMap.TryGetValue(c.UserId, out var un) ? un : "",
                        TourId = c.TourId,
                        TourTitle = tourTitle.TryGetValue(c.TourId, out var tt) ? tt : "",
                        Text = c.Content,
                        Rating = c.Rating,
                        CreatedAt = c.CreatedAt
                    }).ToList()
                };
            }

            /// <summary>Dictionary içeriği aktif dile göre seç. Fallback: tr -> en -> ilk dolu.</summary>
            private static string Pick(IDictionary<string, string>? dict)
            {
                if (dict == null || dict.Count == 0) return "";
                var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                if (dict.TryGetValue(lang, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
                if (dict.TryGetValue("tr", out v) && !string.IsNullOrWhiteSpace(v)) return v;
                if (dict.TryGetValue("en", out v) && !string.IsNullOrWhiteSpace(v)) return v;
                return dict.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
            }
        }
    }

