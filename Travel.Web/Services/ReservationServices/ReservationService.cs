using AutoMapper;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Settings;

namespace Travel.Web.Services.ReservationServices
{
    public class ReservationService : IReservationService
    {

        private readonly IMongoCollection<Reservation> _reservations;
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMongoCollection<AppUser> _users;
        private readonly IMapper _mapper;

        public ReservationService(IMongoDatabase db, IDatabaseSettings s, IMapper mapper)
        {
            _reservations = db.GetCollection<Reservation>(s.ReservationCollectionName);
            _tours = db.GetCollection<Tour>(s.TourCollectionName);
            _users = db.GetCollection<AppUser>(s.UserCollectionName);
            _mapper = mapper;
        }

        public async Task<bool> CancelAsync(string id)
        {
            // Durum değişimi koşullu: aynı rezervasyon iki kez iptal edilip kontenjan iki kez iade edilemez
            var old = await _reservations.FindOneAndUpdateAsync(
                r => r.Id == id && r.Status != ReservationStatus.Cancelled,
                Builders<Reservation>.Update.Set(r => r.Status, ReservationStatus.Cancelled),
                new FindOneAndUpdateOptions<Reservation> { ReturnDocument = ReturnDocument.Before });

            if (old == null) return false;

            await ReturnQuotaAsync(old.TourId, old.TourDateId, old.AdultCount + old.ChildCount);
            return true;
        }

        public async Task<bool> ConfirmAsync(string id)
        {
            var res = await _reservations.UpdateOneAsync(
                r => r.Id == id && r.Status == ReservationStatus.Pending,
                Builders<Reservation>.Update.Set(r => r.Status, ReservationStatus.Confirmed));
            return res.ModifiedCount == 1;
        }

        public Task<long> CountPendingAsync()
           => _reservations.CountDocumentsAsync(r => r.Status == ReservationStatus.Pending);

        public async Task<ReservationResult> CreateAsync(CreateReservation dto, string userId)
        {
            var user = await _users.Find(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null) return Fail(ReservationError.UserNotFound);

            var persons = dto.AdultCount + dto.ChildCount;
            var now = DateTime.UtcNow;

            // kontenjan yetersizse hiçbir şey değişmez,
            // iki kişi aynı anda son kontenjanı alamaz.
            var df = Builders<TourDate>.Filter;
            var filter = Builders<Tour>.Filter.And(
                Builders<Tour>.Filter.Eq(t => t.Id, dto.TourId),
                Builders<Tour>.Filter.Eq(t => t.IsActive, true),
                Builders<Tour>.Filter.ElemMatch(t => t.TourDates, df.And(
                    df.Eq(d => d.Id, dto.TourDateId),
                    df.Gte(d => d.RemainingQuota, persons),
                    df.Gt(d => d.StartDate, now))));

            var tour = await _tours.FindOneAndUpdateAsync(filter,
                Builders<Tour>.Update.Inc("TourDates.$.RemainingQuota", -persons),
                new FindOneAndUpdateOptions<Tour> { ReturnDocument = ReturnDocument.Before });

            if (tour == null)
            {
                // Neden olmadığını bul
                var t = await _tours.Find(x => x.Id == dto.TourId).FirstOrDefaultAsync();
                if (t == null || !t.IsActive) return Fail(ReservationError.TourNotFound);
                var d = t.TourDates.FirstOrDefault(x => x.Id == dto.TourDateId);
                if (d == null) return Fail(ReservationError.DateNotFound);
                if (d.StartDate <= now) return Fail(ReservationError.DatePassed);
                return Fail(ReservationError.NotEnoughQuota);
            }

            var date = tour.TourDates.First(d => d.Id == dto.TourDateId);
            var total = PricingRules.Total(tour.Price, dto.AdultCount, dto.ChildCount);

            var reservation = new Reservation
            {
                TourId = tour.Id,
                TourTitle = tour.Title.TryGetValue("tr", out var tr) ? tr : tour.Title.Values.FirstOrDefault() ?? "",
                TourDateId = date.Id,
                TourStartDate = date.StartDate,
                UserId = user.Id,
                AdultCount = dto.AdultCount,
                ChildCount = dto.ChildCount,
                TotalPrice = total,
                Status = ReservationStatus.Pending,
                ReservationDate = now,
                CustomerFullName = user.FullName,
                CustomerEmail = user.Email,
                CustomerPhone = user.Phone ?? ""
            };

            try
            {
                await _reservations.InsertOneAsync(reservation);
            }
            catch
            {
                await ReturnQuotaAsync(tour.Id, date.Id, persons);   // kayıt yazılamadıysa kontenjanı geri ver
                throw;
            }

            return new ReservationResult(true, ReservationError.None, reservation.Id, total);
        }

        public async Task<List<ResultReservation>> GetAllAsync(ReservationFilter? filter = null)
        {
            filter ??= new ReservationFilter();
            var fb = Builders<Reservation>.Filter;
            var list = new List<FilterDefinition<Reservation>>();

            if (!string.IsNullOrEmpty(filter.TourId)) list.Add(fb.Eq(r => r.TourId, filter.TourId));
            if (!string.IsNullOrEmpty(filter.UserId)) list.Add(fb.Eq(r => r.UserId, filter.UserId));
            if (filter.Status.HasValue) list.Add(fb.Eq(r => r.Status, filter.Status.Value));

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var rx = new BsonRegularExpression(Regex.Escape(filter.Search.Trim()), "i");
                list.Add(fb.Or(fb.Regex(r => r.CustomerFullName, rx), fb.Regex(r => r.CustomerEmail, rx)));
            }
            if (filter.DateFrom.HasValue)
                list.Add(fb.Gte(r => r.ReservationDate, DateTime.SpecifyKind(filter.DateFrom.Value.Date, DateTimeKind.Utc)));
            if (filter.DateTo.HasValue)
                list.Add(fb.Lt(r => r.ReservationDate, DateTime.SpecifyKind(filter.DateTo.Value.Date.AddDays(1), DateTimeKind.Utc)));

            var combined = list.Count > 0 ? fb.And(list) : fb.Empty;
            var result = await _reservations.Find(combined).SortByDescending(r => r.ReservationDate).ToListAsync();
            return _mapper.Map<List<ResultReservation>>(result);
        }
        

        public async Task<ResultReservation?> GetByIdAsync(string id)
        {
            var r = await _reservations.Find(x => x.Id == id).FirstOrDefaultAsync();
            return r == null ? null : _mapper.Map<ResultReservation>(r);
        }

        public Task<List<ResultReservation>> GetByUserAsync(string userId)
           => GetAllAsync(new ReservationFilter { UserId = userId });


        // ---- yardımcılar ----

        private Task ReturnQuotaAsync(string tourId, string dateId, int persons)
        {
            var df = Builders<TourDate>.Filter;
            return _tours.UpdateOneAsync(
                Builders<Tour>.Filter.And(
                    Builders<Tour>.Filter.Eq(t => t.Id, tourId),
                    Builders<Tour>.Filter.ElemMatch(t => t.TourDates, df.Eq(d => d.Id, dateId))),
                Builders<Tour>.Update.Inc("TourDates.$.RemainingQuota", persons));
        }

        private static ReservationResult Fail(ReservationError e) => new(false, e);
    }
}
