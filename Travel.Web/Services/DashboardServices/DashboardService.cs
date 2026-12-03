using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using Travel.Web.DTOs;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Entities;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Settings;

namespace Travel.Web.Services.DashboardServices
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoCollection<Tour> _tours;
        private readonly IMongoCollection<Reservation> _reservations;
        private readonly IMongoCollection<AppUser> _users;
        private readonly IMongoCollection<Comment> _comments;
        private readonly IReservationService _reservationService;
        private readonly IQuestionService _questionService;
        private readonly string _toursName, _categoriesName, _destinationsName;

        public DashboardService(IMongoDatabase db, IDatabaseSettings s,
            IReservationService reservationService, IQuestionService questionService)
        {
            _tours = db.GetCollection<Tour>(s.TourCollectionName);
            _reservations = db.GetCollection<Reservation>(s.ReservationCollectionName);
            _users = db.GetCollection<AppUser>(s.UserCollectionName);
            _comments = db.GetCollection<Comment>(s.CommentCollectionName);
            _reservationService = reservationService;
            _questionService = questionService;
            _toursName = s.TourCollectionName;
            _categoriesName = s.CategoryCollectionName;
            _destinationsName = s.DestinationCollectionName;
        }

        // Status string de, sayı da saklanmış olsa çalışsın diye iki biçimi de kabul ediyoruz
        private static readonly BsonArray CancelledValues = new() { "Cancelled", 2 };
        private static readonly BsonArray ConfirmedValues = new() { "Confirmed", 1 };



        public async Task<DashboardData> GetAsync()
        {
            var tr = new CultureInfo("tr-TR");
            var thisMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0, DateTimeKind.Local);
            var rangeStartUtc = thisMonth.AddMonths(-5).ToUniversalTime();   // bu ay dahil son 6 ay

            var data = new DashboardData();

            // Basit sayımlar
            data.TotalTours = (int)await _tours.CountDocumentsAsync(_ => true);
            data.ActiveTours = (int)await _tours.CountDocumentsAsync(t => t.IsActive);
            data.PassiveTours = data.TotalTours - data.ActiveTours;
            data.TotalReservations = (int)await _reservations.CountDocumentsAsync(_ => true);
            data.TotalUsers = (int)await _users.CountDocumentsAsync(_ => true);
            data.PendingReservations = (int)await _reservationService.CountPendingAsync();
            data.PendingQuestions = (int)await _questionService.CountPendingAsync();

            // En çok rezervasyon alan 5 tur
            var top = await _reservations.Aggregate(Pipe<Reservation>(
                NotCancelled(),
                Stage("""{ $group: { _id: "$TourId", Reservations: { $sum: 1 }, Persons: { $sum: { $add: ["$AdultCount", "$ChildCount"] } } } }"""),
                Stage("""{ $sort: { Reservations: -1, Persons: -1 } }"""),
                Stage("""{ $limit: 5 }"""),
                Lookup(_toursName, "_id", "tour"),
                Stage("""{ $unwind: "$tour" }"""),
                Stage("""{ $project: { _id: 0, Title: "$tour.Title", Cover: "$tour.CoverImageUrl", Reservations: 1, Persons: 1 } }""")
            )).ToListAsync();

            data.TopTours = top.Select(d => new TopTourItem
            {
                Title = Loc(d, "Title"),
                CoverImageUrl = Str(d, "Cover"),
                Reservations = d["Reservations"].ToInt32(),
                Persons = d["Persons"].ToInt32()
            }).ToList();

            // Kategori bazında tur sayısı
            var cats = await _tours.Aggregate(Pipe<Tour>(
                Stage("""{ $group: { _id: "$CategoryId", Count: { $sum: 1 } } }"""),
                Lookup(_categoriesName, "_id", "cat"),
                Stage("""{ $unwind: { path: "$cat", preserveNullAndEmptyArrays: true } }"""),
                Stage("""{ $project: { _id: 0, Name: "$cat.Name", Count: 1 } }"""),
                Stage("""{ $sort: { Count: -1 } }""")
            )).ToListAsync();

            data.CategoryTourCounts = cats.Select(d => new NameCount
            {
                Name = Loc(d, "Name", "Kategorisiz"),
                Count = d["Count"].ToInt32()
            }).ToList();

            // Destinasyon bazında rezervasyon sayısı
            var dests = await _reservations.Aggregate(Pipe<Reservation>(
                NotCancelled(),
                Lookup(_toursName, "TourId", "tour"),
                Stage("""{ $unwind: "$tour" }"""),
                Stage("""{ $group: { _id: "$tour.DestinationId", Count: { $sum: 1 } } }"""),
                Lookup(_destinationsName, "_id", "dest"),
                Stage("""{ $unwind: { path: "$dest", preserveNullAndEmptyArrays: true } }"""),
                Stage("""{ $project: { _id: 0, Name: "$dest.Name", Count: 1 } }"""),
                Stage("""{ $sort: { Count: -1 } }""")
            )).ToListAsync();

            data.DestinationReservations = dests.Select(d => new NameCount
            {
                Name = Loc(d, "Name", "Destinasyonsuz"),
                Count = d["Count"].ToInt32()
            }).ToList();

            // Aylık rezervasyon sayıları (son 6 ay)
            var monthStage = new BsonDocument("$match", new BsonDocument
            {
                { "Status", new BsonDocument("$nin", CancelledValues) },
                { "ReservationDate", new BsonDocument("$gte", new BsonDateTime(rangeStartUtc)) }
            });

            var monthly = await _reservations.Aggregate(Pipe<Reservation>(
                monthStage,
                Stage("""
                    { $group: { _id: {
                        Year:  { $year:  { date: "$ReservationDate", timezone: "Europe/Istanbul" } },
                        Month: { $month: { date: "$ReservationDate", timezone: "Europe/Istanbul" } } },
                      Count: { $sum: 1 } } }
                    """)
            )).ToListAsync();

            var byMonth = monthly.ToDictionary(
                d => (d["_id"]["Year"].ToInt32(), d["_id"]["Month"].ToInt32()),
                d => d["Count"].ToInt32());

            for (var i = 0; i < 6; i++)   // veri olmayan aylar 0 olarak görünsün
            {
                var m = thisMonth.AddMonths(-5 + i);
                byMonth.TryGetValue((m.Year, m.Month), out var c);
                data.Monthly.Add(new MonthCount { Label = m.ToString("MMMM", tr), Count = c });
            }
            data.ThisMonthReservations = data.Monthly[5].Count;
            data.LastMonthReservations = data.Monthly[4].Count;

            // En yüksek gelir sağlayan tur (onaylananlar)
            var rev = await _reservations.Aggregate(Pipe<Reservation>(
                new BsonDocument("$match", new BsonDocument("Status", new BsonDocument("$in", ConfirmedValues))),
                Stage("""{ $group: { _id: "$TourId", Revenue: { $sum: "$TotalPrice" }, Reservations: { $sum: 1 } } }"""),
                Stage("""{ $sort: { Revenue: -1 } }"""),
                Stage("""{ $limit: 1 }"""),
                Lookup(_toursName, "_id", "tour"),
                Stage("""{ $unwind: "$tour" }"""),
                Stage("""{ $project: { _id: 0, Title: "$tour.Title", Cover: "$tour.CoverImageUrl", Revenue: 1, Reservations: 1 } }""")
            )).FirstOrDefaultAsync();

            if (rev != null)
                data.TopRevenueTour = new TopTourItem
                {
                    Title = Loc(rev, "Title"),
                    CoverImageUrl = Str(rev, "Cover"),
                    Reservations = rev["Reservations"].ToInt32(),
                    Revenue = rev["Revenue"].ToDecimal()
                };

            // Ortalama tur puanı
            var ratings = await _comments.Aggregate(Pipe<Comment>(
                Stage("""{ $group: { _id: "$TourId", Average: { $avg: "$Rating" }, Count: { $sum: 1 } } }"""),
                Stage("""{ $sort: { Average: -1, Count: -1 } }"""),
                Lookup(_toursName, "_id", "tour"),
                Stage("""{ $unwind: "$tour" }"""),
                Stage("""{ $project: { _id: 0, Title: "$tour.Title", Average: 1, Count: 1 } }""")
            )).ToListAsync();

            var all = ratings.Select(d => new TourRatingItem
            {
                Title = Loc(d, "Title"),
                Average = Math.Round(d["Average"].ToDouble(), 1),
                Count = d["Count"].ToInt32()
            }).ToList();

            data.RatingCount = all.Sum(r => r.Count);
            data.OverallRating = data.RatingCount == 0 ? 0
                : Math.Round(ratings.Sum(d => d["Average"].ToDouble() * d["Count"].ToInt32()) / data.RatingCount, 1);
            data.TourRatings = all.Take(5).ToList();

            // Listeler 
            data.RecentReservations = (await _reservationService.GetAllAsync()).Take(5).ToList();
            data.PendingQuestionList = (await _questionService.GetAllAsync(
                new QuestionFilter { Status = QuestionStatus.Pending })).Take(3).ToList();

            return data;
        }






        // ---------- yardımcılar ----------
        private static PipelineDefinition<T, BsonDocument> Pipe<T>(params BsonDocument[] stages)
            => PipelineDefinition<T, BsonDocument>.Create(stages);

        private static BsonDocument Stage(string json) => BsonDocument.Parse(json);

        private static BsonDocument NotCancelled()
            => new("$match", new BsonDocument("Status", new BsonDocument("$nin", CancelledValues)));

        private static BsonDocument Lookup(string from, string localField, string alias)
            => new("$lookup", new BsonDocument
            {
                { "from", from }, { "localField", localField }, { "foreignField", "_id" }, { "as", alias }
            });

        private static string Str(BsonDocument d, string key)
            => d.TryGetValue(key, out var v) && v.IsString ? v.AsString : "";

        // Çok dilli alanı (tr, sonra en, de, ru) okur
        private static string Loc(BsonDocument d, string key, string fallback = "—")
        {
            if (!d.TryGetValue(key, out var v) || !v.IsBsonDocument) return fallback;
            var doc = v.AsBsonDocument;
            foreach (var lang in new[] { "tr", "en", "de", "ru" })
                if (doc.TryGetValue(lang, out var s) && s.IsString && !string.IsNullOrWhiteSpace(s.AsString))
                    return s.AsString;
            return fallback;
        }
    }
}
