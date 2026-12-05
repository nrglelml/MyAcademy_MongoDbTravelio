using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.UiServices
{
    public interface IUserDashboardService { Task<UserDashboardVm> GetAsync(string userId); }

    public class UserDashboardService(ITourService _tours, IMongoDatabase _db) : IUserDashboardService
    {
        static string G(BsonDocument d, string name)
        {
            var camel = char.ToLowerInvariant(name[0]) + name[1..];
            var v = d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
            return v.IsBsonNull ? "" : v.ToString()!;
        }
        static DateTime? Dt(BsonDocument d, string name)
        {
            var camel = char.ToLowerInvariant(name[0]) + name[1..];
            var v = d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
            return v.IsValidDateTime ? v.ToLocalTime() : null;
        }
        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var k in new[] { lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }
        async Task<List<BsonDocument>> Mine(string col, string userId) =>
            (await _db.GetCollection<BsonDocument>(col).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
            .Where(d => G(d, "UserId") == userId).ToList();

        public async Task<UserDashboardVm> GetAsync(string userId)
        {
            var tours = (await _tours.GetAllAsync(new TourFilterDto())).ToDictionary(t => t.Id);
            string Title(string tourId) => tours.TryGetValue(tourId, out var t) ? Pick(t.Title) : "—";
            var today = DateTime.Today;
            var vm = new UserDashboardVm();
            var acts = new List<(DateTime When, string Kind, string Title)>();

            // rezervasyonlar
            NextTripVm? next = null;
            foreach (var r in await Mine("Reservations", userId))
            {
                Enum.TryParse<ReservationStatus>(G(r, "Status"), true, out var st);
                var tourId = G(r, "TourId");
                if (Dt(r, "CreatedAt") is { } created) acts.Add((created, "Reserved", Title(tourId)));
                if (st == ReservationStatus.Cancelled) continue;
                if (!tours.TryGetValue(tourId, out var t)) continue;
                var date = t.TourDates?.FirstOrDefault(x => x.Id == G(r, "TourDateId"));
                if (date == null) continue;

                var start = date.StartDate.Date;
                var end = start.AddDays(Math.Max(0, t.DurationDays - 1));
                if (end < today) { vm.CompletedCount++; continue; }

                vm.UpcomingCount++;
                if (next == null || start < next.Start)
                {
                    var id = G(r, "_id") is "" ? G(r, "Id") : G(r, "_id");
                    next = new NextTripVm
                    {
                        TourId = tourId,
                        TourTitle = Pick(t.Title),
                        Country = t.Country ?? "",
                        CoverImageUrl = t.CoverImageUrl,
                        Start = start,
                        End = end,
                        Days = t.DurationDays,
                        DaysLeft = Math.Max(0, (start - today).Days),
                        Status = st,
                        ReservationNo = "TRV-" + (id.Length > 6 ? id[^6..] : id).ToUpperInvariant()
                    };
                }
            }
            vm.Next = next;

            // yorumlar, favoriler, sorular
            var comments = await Mine("Comments", userId);
            vm.ReviewCount = comments.Count;
            foreach (var c in comments) if (Dt(c, "CreatedAt") is { } d) acts.Add((d, "Reviewed", Title(G(c, "TourId"))));

            var favs = await Mine("Favorites", userId);
            vm.FavoriteCount = favs.Count;
            foreach (var f in favs) if (Dt(f, "CreatedAt") is { } d) acts.Add((d, "Favorited", Title(G(f, "TourId"))));

            foreach (var q in await Mine("Questions", userId)) if (Dt(q, "CreatedAt") is { } d) acts.Add((d, "Asked", Title(G(q, "TourId"))));

            vm.Activities = acts.OrderByDescending(a => a.When).Take(5)
                .Select(a => new ActivityVm(a.Kind, a.Title, Math.Max(0, (today - a.When.Date).Days))).ToList();
            return vm;
        }
    }
}
