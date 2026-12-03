using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Services.TourServices
{
    public class TourServices : ITourServices
    {
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMongoCollection<Category> _categories;
        private readonly IMongoCollection<Destination> _destinations;
        private readonly IMongoCollection<Reservation> _reservations;
        private readonly IMongoCollection<Comment> _comments;
        private readonly IMongoCollection<Question> _questions;
        private readonly IMongoCollection<Favorite> _favorites;
        private readonly IMapper _mapper;

        public TourServices(IMongoDatabase database,IDatabaseSettings databaseSettings,IMapper mapper)
        {
            _tours = database.GetCollection<Tour>(databaseSettings.TourCollectionName);
            _categories = database.GetCollection<Category>(databaseSettings.CategoryCollectionName);
            _destinations = database.GetCollection<Destination>(databaseSettings.DestinationCollectionName);
            _reservations = database.GetCollection<Reservation>(databaseSettings.ReservationCollectionName);
            _comments = database.GetCollection<Comment>(databaseSettings.CommentCollectionName);
            _questions = database.GetCollection<Question>(databaseSettings.QuestionCollectionName);
            _favorites = database.GetCollection<Favorite>(databaseSettings.FavoriteCollectionName);
            _mapper = mapper;
        }
        public async Task CreateAsync(CreateTour dto)
        {
           var tour = _mapper.Map<Tour>(dto);
            Normalize(tour);

            // Yeni tarihte kalan kontenjan = toplam kontenjan
            foreach (var d in tour.TourDates) d.RemainingQuota = d.Quota;

            tour.CreatedAt = DateTime.UtcNow;
            await _tours.InsertOneAsync(tour);
        }

        public async Task<bool> DeleteAsync(string id)
        {
            var hasActive = await _reservations.Find(r =>
               r.TourId == id && r.Status != ReservationStatus.Cancelled).AnyAsync();
            if (hasActive) return false;

            await _tours.DeleteOneAsync(t => t.Id == id);
            await _comments.DeleteManyAsync(c => c.TourId == id);
            await _questions.DeleteManyAsync(q => q.TourId == id);
            await _favorites.DeleteManyAsync(f => f.TourId == id);
            return true;
        }

        public async Task<List<ResultTour>> GetAllAsync(TourFilterDto? filter = null)
        {
            filter ??= new TourFilterDto();
            var fb = Builders<Tour>.Filter;
            var filters = new List<FilterDefinition<Tour>>();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                // Başlıkta 4 dilde de arar
                var rx = new BsonRegularExpression(Regex.Escape(filter.Search.Trim()), "i");
                filters.Add(fb.Or(
                    fb.Regex("Title.tr", rx), fb.Regex("Title.en", rx),
                    fb.Regex("Title.de", rx), fb.Regex("Title.ru", rx)));
            }
            if (!string.IsNullOrEmpty(filter.CategoryId))
                filters.Add(fb.Eq(t => t.CategoryId, filter.CategoryId));
            if (!string.IsNullOrEmpty(filter.DestinationId))
                filters.Add(fb.Eq(t => t.DestinationId, filter.DestinationId));
            if (filter.IsActive.HasValue)
                filters.Add(fb.Eq(t => t.IsActive, filter.IsActive.Value));
            if (filter.MinPrice.HasValue)
                filters.Add(fb.Gte(t => t.Price, filter.MinPrice.Value));
            if (filter.MaxPrice.HasValue)
                filters.Add(fb.Lte(t => t.Price, filter.MaxPrice.Value));

            if (filter.StartDateFrom.HasValue || filter.StartDateTo.HasValue)
            {
                var df = Builders<TourDate>.Filter;
                var dateFilters = new List<FilterDefinition<TourDate>>();
                if (filter.StartDateFrom.HasValue)
                    dateFilters.Add(df.Gte(d => d.StartDate, ToUtcDate(filter.StartDateFrom.Value)));
                if (filter.StartDateTo.HasValue)
                    dateFilters.Add(df.Lte(d => d.StartDate, ToUtcDate(filter.StartDateTo.Value)));
                filters.Add(fb.ElemMatch(t => t.TourDates, df.And(dateFilters)));
            }

            var combined = filters.Count > 0 ? fb.And(filters) : fb.Empty;
            var tours = await _tours.Find(combined).SortByDescending(t => t.CreatedAt).ToListAsync();

            var result = _mapper.Map<List<ResultTour>>(tours);
            await FillNamesAsync(result);
            return result;
        }

        public async Task<ResultTour?> GetByIdAsync(string id)
        {
            var tour = await _tours.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (tour == null) return null;

            var result = _mapper.Map<ResultTour>(tour);
            await FillNamesAsync(new List<ResultTour> { result });
            return result;
        }

        public async Task ToggleActiveAsync(string id)
        {
            var tour = await _tours.Find(t => t.Id == id).FirstOrDefaultAsync();
            if (tour == null) return;

            await _tours.UpdateOneAsync(t => t.Id == id,
                Builders<Tour>.Update.Set(t => t.IsActive, !tour.IsActive));
        }

        public async Task UpdateAsync(UpdateTour dto)
        {
            var existing = await _tours.Find(t => t.Id == dto.Id).FirstOrDefaultAsync();
            if (existing == null) return;

            // Map'ten önce eski tarihlerin kontenjan durumunu sakla 
            var oldDates = existing.TourDates.ToDictionary(d => d.Id, d => (d.Quota, d.RemainingQuota));

            _mapper.Map(dto, existing);
            Normalize(existing);

            // Silinen tarihlerde aktif rezervasyon varsa güncellemeyi durdur
            var keptIds = existing.TourDates.Select(d => d.Id).ToHashSet();
            var removedIds = oldDates.Keys.Where(id => !keptIds.Contains(id)).ToList();
            if (removedIds.Count > 0)
            {
                var hasReservations = await _reservations.Find(r =>
                    r.TourId == existing.Id &&
                    removedIds.Contains(r.TourDateId) &&
                    r.Status != ReservationStatus.Cancelled).AnyAsync();

                if (hasReservations)
                    throw new InvalidOperationException("Rezervasyonu bulunan bir tur tarihi silinemez.");
            }

            // Kontenjan: rezerve edilen kişi sayısı korunur
            foreach (var d in existing.TourDates)
            {
                if (oldDates.TryGetValue(d.Id, out var old))
                {
                    var reserved = old.Quota - old.RemainingQuota;
                    d.RemainingQuota = Math.Max(0, d.Quota - reserved);
                }
                else
                {
                    d.RemainingQuota = d.Quota;
                }
            }

            await _tours.ReplaceOneAsync(t => t.Id == existing.Id, existing);

        }





        // ---- yardımcılar ----

        private static DateTime ToUtcDate(DateTime d) => DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);

        private static void Normalize(Tour tour)
        {
            // Tarihleri UTC olarak saklıyoruz, yoksa Mongo saat farkı yüzünden bir gün geri kayabilir
            foreach (var d in tour.TourDates) d.StartDate = ToUtcDate(d.StartDate);

            tour.GalleryImages = tour.GalleryImages.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            tour.Features = tour.Features.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            tour.TourDates = tour.TourDates.OrderBy(d => d.StartDate).ToList();
            tour.DayPrograms = tour.DayPrograms.OrderBy(d => d.DayNumber).ToList();
        }

        private async Task FillNamesAsync(List<ResultTour> tours)
        {
            var cats = (await _categories.Find(_ => true).ToListAsync()).ToDictionary(c => c.Id, c => c.Name);
            var dests = (await _destinations.Find(_ => true).ToListAsync()).ToDictionary(d => d.Id, d => d.Name);

            foreach (var t in tours)
            {
                if (cats.TryGetValue(t.CategoryId, out var cn)) t.CategoryName = cn;
                if (dests.TryGetValue(t.DestinationId, out var dn)) t.DestinationName = dn;
            }
        }
    }
}
