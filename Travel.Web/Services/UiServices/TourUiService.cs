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
    public interface ITourUiService
    {
        Task<TourListVm> GetAsync(TourListQuery q);
    }
    public class TourUiService(IMongoDatabase db,
        ITourService tours,
        ICategoryService categories,
        IDestinationService destinations) : ITourUiService
    {
        private const int PageSize = 6;
        private const string ReservationsCol = "Reservations";
        private const string CommentsCol = "Comments";
        public async Task<TourListVm> GetAsync(TourListQuery q)
        {
            //Sorgu normalizasyonu (ana sayfa / destinasyon linkleri tek seçimle gelir)
            if (!string.IsNullOrEmpty(q.DestinationId) && !q.Dest.Contains(q.DestinationId)) q.Dest.Add(q.DestinationId);
            if (!string.IsNullOrEmpty(q.CategoryId) && !q.Cat.Contains(q.CategoryId)) q.Cat.Add(q.CategoryId);
            q.Page = Math.Max(1, q.Page);
            if (string.IsNullOrEmpty(q.Sort)) q.Sort = "onerilen";

            var cats = (await categories.GetAllAsync()).Where(c => c.IsActive).ToList();
            var dests = (await destinations.GetAllAsync()).Where(d => d.IsActive).ToList();
            var all = (await tours.GetAllAsync(new TourFilterDto { IsActive = true })).ToList();

            var catMap = cats.ToDictionary(c => c.Id, c => Pick(c.Name));
            var destMap = dests.ToDictionary(d => d.Id, d => Pick(d.Name));

            // tur başına rezervasyon (iptaller hariç) ve ortalama puan
            var resCounts = await db.GetCollection<Reservation>(ReservationsCol).Aggregate()
                .Match(r => r.Status != ReservationStatus.Cancelled)
                .Group(r => r.TourId, g => new { TourId = g.Key, Count = g.Count() })
                .ToListAsync();
            var resMap = resCounts.ToDictionary(x => x.TourId, x => x.Count);

            var ratings = await db.GetCollection<Comment>(CommentsCol).Aggregate()
                .Group(c => c.TourId, g => new { TourId = g.Key, Avg = g.Average(x => x.Rating), Count = g.Count() })
                .ToListAsync();
            var ratingMap = ratings.ToDictionary(x => x.TourId, x => x);

            // --- Filtreler ---
            var list = all.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(q.Q))
            {
                var s = q.Q.Trim();
                list = list.Where(t =>
                    (t.Title?.Values.Any(v => v != null && v.Contains(s, StringComparison.CurrentCultureIgnoreCase)) ?? false)
                    || (t.City ?? "").Contains(s, StringComparison.CurrentCultureIgnoreCase)
                    || (t.Country ?? "").Contains(s, StringComparison.CurrentCultureIgnoreCase));
            }

            if (q.Dest.Count > 0)
                list = list.Where(t => t.DestinationId != null && q.Dest.Contains(t.DestinationId));

            if (q.Cat.Count > 0)
                list = list.Where(t => t.CategoryId != null && q.Cat.Contains(t.CategoryId));

            if (q.Dur.Count > 0)
            {
                var rs = TourFilterOptions.Durations.Where(r => q.Dur.Contains(r.Key)).ToList();
                list = list.Where(t => rs.Any(r => t.DurationDays >= r.Min && t.DurationDays <= r.Max));
            }

            if (q.Price.Count > 0)
            {
                var rs = TourFilterOptions.Prices.Where(r => q.Price.Contains(r.Key)).ToList();
                list = list.Where(t => rs.Any(r => t.Price >= r.Min && t.Price < r.Max));
            }

            var ro = TourFilterOptions.Ratings.FirstOrDefault(r => r.Key == q.Rating);
            if (ro != null)
                list = list.Where(t => ratingMap.TryGetValue(t.Id, out var rr) && rr.Avg >= ro.Min);

            if (q.StartDate.HasValue)
            {
                var from = q.StartDate.Value.Date;
                list = list.Where(t => t.TourDates != null &&
                                       t.TourDates.Any(d => d.StartDate.ToLocalTime().Date >= from));
            }

            //sorting
            list = q.Sort switch
            {
                "puan" => list.OrderByDescending(t => ratingMap.TryGetValue(t.Id, out var r) ? r.Avg : 0),
                "fiyat-artan" => list.OrderBy(t => t.Price),
                "fiyat-azalan" => list.OrderByDescending(t => t.Price),
                "yeni" => list.OrderByDescending(t => t.Id, StringComparer.Ordinal), // ObjectId zamana göre artar
                _ => list.OrderByDescending(t => resMap.TryGetValue(t.Id, out var n) ? n : 0) // önerilen
            };

            var filtered = list.ToList();

            // paging
            var total = filtered.Count;
            var pageCount = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            q.Page = Math.Min(q.Page, pageCount);
            var pageItems = filtered.Skip((q.Page - 1) * PageSize).Take(PageSize).ToList();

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

            var destCounts = all.Where(t => t.DestinationId != null)
                .GroupBy(t => t.DestinationId!).ToDictionary(g => g.Key, g => g.Count());
            var catCounts = all.Where(t => t.CategoryId != null)
                .GroupBy(t => t.CategoryId!).ToDictionary(g => g.Key, g => g.Count());

            return new TourListVm
            {
                Tours = pageItems.Select(ToCard).ToList(),
                Total = total,
                Page = q.Page,
                PageCount = pageCount,
                Query = q,
                Destinations = dests.Select(d => new FilterOption(d.Id, destMap[d.Id],
                    destCounts.TryGetValue(d.Id, out var n) ? n : 0)).ToList(),
                Categories = cats.Select(c => new FilterOption(c.Id, catMap[c.Id],
                    catCounts.TryGetValue(c.Id, out var n) ? n : 0)).ToList()
            };
        }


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
