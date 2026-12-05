using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using System.Security.Claims;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.TourServices;
using Travel.Web.Settings;

namespace Travel.Web.Areas.User.Controllers
{
    public class FavoritesController(IMongoDatabase _db, ITourService _tours, IStringLocalizer<SharedResource> L,IDatabaseSettings _s) : BaseUserController
    {
        string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        IMongoCollection<Favorite> Favs => _db.GetCollection<Favorite>(_s.FavoriteCollectionName);

        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var k in new[] { lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var mine = await Favs.Find(f => f.UserId == UserId).SortByDescending(f => f.CreatedAt).ToListAsync();
            var ids = mine.Select(f => f.TourId).ToList();

            var tours = (await _tours.GetAllAsync(new TourFilterDto { IsActive = true }))
                        .Where(t => ids.Contains(t.Id)).ToDictionary(t => t.Id);

            // puan ortalaması (yorumlardan)
            var comments = await _db.GetCollection<BsonDocument>(_s.CommentCollectionName).Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
            string G(BsonDocument d, string n) { var c = char.ToLowerInvariant(n[0]) + n[1..]; var v = d.Contains(n) ? d[n] : d.Contains(c) ? d[c] : BsonNull.Value; return v.IsBsonNull ? "" : v.ToString()!; }

            var list = new List<TourCardVm>();
            foreach (var id in ids)
            {
                if (!tours.TryGetValue(id, out var t)) continue;
                var rs = comments.Where(c => G(c, "TourId") == id && int.TryParse(G(c, "Rating"), out _))
                                 .Select(c => int.Parse(G(c, "Rating"))).ToList();
                list.Add(new TourCardVm
                {
                    Id = t.Id,
                    Title = Pick(t.Title),
                    Country = t.Country ?? "",
                    City = t.City ?? "",
                    DurationDays = t.DurationDays,
                    Price = t.Price,
                    CoverImageUrl = t.CoverImageUrl,
                    AvgRating = rs.Count == 0 ? 0 : rs.Average(),
                    RatingCount = rs.Count
                });
            }
            return View(list);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(string tourId, string? returnUrl)
        {
            IActionResult back = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
    ? Redirect(returnUrl)
    : RedirectToAction("Details", "Tour", new { area = "", id = tourId });

            if (string.IsNullOrEmpty(tourId)) { TempData["FvError"] = L["Fv_Failed"].Value; return back; }

            var existing = await Favs.Find(f => f.UserId == UserId && f.TourId == tourId).FirstOrDefaultAsync();
            if (existing != null)
            {
                await Favs.DeleteOneAsync(f => f.Id == existing.Id);
                TempData["FvOk"] = L["Fv_Removed"].Value;
                return back;
            }

            // olmayan bir tur favoriye eklenmesin
            var tourExists = (await _tours.GetAllAsync(new TourFilterDto { IsActive = true })).Any(t => t.Id == tourId);
            if (!tourExists) { TempData["FvError"] = L["Fv_Failed"].Value; return back; }

            await Favs.InsertOneAsync(new Favorite { UserId = UserId, TourId = tourId, CreatedAt = DateTime.UtcNow });
            TempData["FvOk"] = L["Fv_Added"].Value;
            return back;
        }
    }
}

