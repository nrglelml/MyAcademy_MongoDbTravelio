using MongoDB.Bson;
using MongoDB.Driver;
using System.Collections;
using System.Globalization;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Helpers;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Services.UiServices
{
    public interface ITourDetailUiService { Task<TourDetailVm?> GetAsync(string id, string? userId); }

    public class TourDetailUiService(ITourService _tours, IQuestionService _questions, IMongoDatabase _db) : ITourDetailUiService
    {

        public async Task<TourDetailVm?> GetAsync(string id, string? userId)
        {
            var all = await _tours.GetAllAsync(new TourFilterDto { IsActive = true });
            var t = all.FirstOrDefault(x => x.Id == id);
            if (t == null) return null;

            var vm = new TourDetailVm
            {
                Id = t.Id,
                Title = Pick(t.Title),
                Description = Pick(t.Description),
                Country = t.Country,
                City = t.City,
                DurationDays = t.DurationDays,
                Price = t.Price,
                ChildRate = PricingRules.ChildRate,
                Images = (t.GalleryImages ?? new()).Where(x => !string.IsNullOrWhiteSpace(x)).ToList()
            };
            if (vm.Images.Count == 0 && !string.IsNullOrEmpty(t.CoverImageUrl)) vm.Images.Add(t.CoverImageUrl);
            else if (!string.IsNullOrEmpty(t.CoverImageUrl) && !vm.Images.Contains(t.CoverImageUrl)) vm.Images.Insert(0, t.CoverImageUrl);

            // öne çıkanlar
            if (t.Features is IEnumerable fe && !(t.Features is string))
                foreach (var f in fe) { var s = Text(f); if (s != "") vm.Features.Add(s); }

            // program
            foreach (var d in (t.DayPrograms ?? new()).OrderBy(x => x.DayNumber))
                vm.Days.Add(new DayVm(d.DayNumber, Text(d.Title), Text(d.Description), Text(d.City), Text(d.Transport), Text(d.Meal)));
            vm.Route = vm.Days.Select(d => d.City).Where(c => c != "").Distinct().ToList();
            if (vm.Route.Count == 0 && !string.IsNullOrEmpty(t.City)) vm.Route.Add(t.City);

            // kategori / destinasyon adı databaseden
            vm.Category = await NameOf("Categories", t.CategoryId);
            vm.Destination = await NameOf("Destinations", t.DestinationId);

            // tarihler
            var culture = CultureInfo.CurrentUICulture;
            foreach (var d in (t.TourDates ?? new()).Where(x => x.StartDate.Date >= DateTime.Today).OrderBy(x => x.StartDate))
            {
                var end = d.StartDate.AddDays(Math.Max(0, t.DurationDays - 1));
                var label = $"{d.StartDate.ToString("d MMM", culture)} - {end.ToString("d MMM", culture)}";
                vm.Dates.Add(new DateOptVm(d.Id, label, d.RemainingQuota, d.RemainingQuota <= 0, d.RemainingQuota is > 0 and <= 10));
            }

            // yorumlar
            var users = (await All("Users")).ToDictionary(u => G(u, "_id") is "" ? G(u, "Id") : G(u, "_id"), u => G(u, "FullName"));
            var comments = (await All("Comments")).Where(c => G(c, "TourId") == id).ToList();
            foreach (var c in comments.OrderByDescending(c => GV(c, "CreatedAt").IsValidDateTime ? GV(c, "CreatedAt").ToUniversalTime() : DateTime.MinValue))
            {
                var rating = GV(c, "Rating").IsNumeric ? GV(c, "Rating").ToInt32() : 0;
                if (rating is < 1 or > 5) continue;
                vm.StarCounts[rating]++;
                users.TryGetValue(G(c, "UserId"), out var name);
                var created = GV(c, "CreatedAt").IsValidDateTime ? GV(c, "CreatedAt").ToLocalTime() : DateTime.Now;
                vm.Reviews.Add(new ReviewVm(name ?? "", created, rating, G(c, "Content")));
            }
            vm.RatingCount = vm.Reviews.Count;
            vm.AvgRating = vm.RatingCount == 0 ? 0 : vm.Reviews.Average(r => r.Rating);

            // sorular (yalnızca cevaplananlar)
            var qs = await _questions.GetByTourAsync(id);
            vm.Questions = qs.Where(q => !string.IsNullOrWhiteSpace(q.AnswerText))
                             .Select(q => new QaVm(q.UserFullName, q.QuestionText, q.AnswerText)).ToList();

            // favori
            if (!string.IsNullOrEmpty(userId))
                vm.IsFavorite = (await All("Favorites")).Any(f => G(f, "UserId") == userId && G(f, "TourId") == id);

            // benzer turlar
            var ratings = comments.GroupBy(c => G(c, "TourId"));
            var similar = all.Where(x => x.Id != id && (x.CategoryId == t.CategoryId || x.DestinationId == t.DestinationId))
                             .OrderByDescending(x => x.CategoryId == t.CategoryId).Take(3).ToList();
            var allComments = await All("Comments");
            foreach (var s in similar)
            {
                var rs = allComments.Where(c => G(c, "TourId") == s.Id && GV(c, "Rating").IsNumeric).Select(c => GV(c, "Rating").ToInt32()).ToList();
                var next = (s.TourDates ?? new()).Where(d => d.StartDate.Date >= DateTime.Today && d.RemainingQuota > 0).OrderBy(d => d.StartDate).FirstOrDefault();
                vm.Similar.Add(new TourCardVm
                {
                    Id = s.Id,
                    Title = Pick(s.Title),
                    Country = s.Country,
                    City = s.City,
                    DurationDays = s.DurationDays,
                    Price = s.Price,
                    CoverImageUrl = s.CoverImageUrl,
                    AvgRating = rs.Count == 0 ? 0 : rs.Average(),
                    RatingCount = rs.Count,
                    NextDate = next?.StartDate,
                    SoldOut = next == null
                });
            }
            return vm;
        }

        async Task<string> NameOf(string col, string? id)
        {
            if (string.IsNullOrEmpty(id)) return "";
            var d = (await All(col)).FirstOrDefault(x => (G(x, "_id") is "" ? G(x, "Id") : G(x, "_id")) == id);
            if (d == null) return "";
            var n = GV(d, "Name");
            if (n.IsBsonDocument) { var doc = n.AsBsonDocument; foreach (var k in new[] { Lang, "tr", "en" }) if (doc.Contains(k) && doc[k].IsString && doc[k].AsString != "") return doc[k].AsString; return ""; }
            return n.IsBsonNull ? "" : n.ToString()!;
        }



        static string Lang => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            foreach (var k in new[] { Lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }
        // Alan tipi string / sözlük olabilir
        static string Text(object? o) => o switch
        {
            null => "",
            string s => s,
            IDictionary<string, string> d => Pick(d),
            _ => o.ToString() ?? ""
        };
        static string G(BsonDocument d, string name)
        {
            var camel = char.ToLowerInvariant(name[0]) + name[1..];
            var v = d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
            return v.IsBsonNull ? "" : v.ToString()!;
        }
        static BsonValue GV(BsonDocument d, string name)
        {
            var camel = char.ToLowerInvariant(name[0]) + name[1..];
            return d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
        }
        async Task<List<BsonDocument>> All(string col) =>
            await _db.GetCollection<BsonDocument>(col).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();

    }
}
