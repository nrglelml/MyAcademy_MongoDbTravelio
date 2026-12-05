using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using System.Security.Claims;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;
using Travel.Web.Settings;

namespace Travel.Web.Areas.User.Controllers
{
    public class ReservationController(IMongoDatabase _db,IReservationService _reservation, ITourService _tours,IStringLocalizer<SharedResource> L, IDatabaseSettings _s) : BaseUserController
    {
        string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        static string G(BsonDocument d, string name)
        {
            var camel = char.ToLowerInvariant(name[0]) + name[1..];
            var v = d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
            return v.IsBsonNull ? "" : v.ToString()!;
        }
        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var k in new[] { lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }
        public async Task<IActionResult> Index()
        {
            var docs = await _db.GetCollection<BsonDocument>(_s.ReservationCollectionName)
           .Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
            var mine = docs.Where(d => G(d, "UserId") == UserId).ToList();

            var tours = (await _tours.GetAllAsync(new TourFilterDto())).ToDictionary(t => t.Id);
            var list = new List<UserReservationVm>();
            foreach (var d in mine)
            {
                tours.TryGetValue(G(d, "TourId"), out var t);
                var date = t?.TourDates?.FirstOrDefault(x => x.Id == G(d, "TourDateId"));
                Enum.TryParse<ReservationStatus>(G(d, "Status"), true, out var st);
                var created = d.Contains("CreatedAt") && d["CreatedAt"].IsValidDateTime ? d["CreatedAt"].ToLocalTime() : DateTime.MinValue;
                decimal.TryParse(G(d, "TotalPrice"), NumberStyles.Any, CultureInfo.InvariantCulture, out var total);
                int.TryParse(G(d, "AdultCount"), out var ad);
                int.TryParse(G(d, "ChildCount"), out var ch);

                list.Add(new UserReservationVm
                {
                    Id = G(d, "_id") is "" ? G(d, "Id") : G(d, "_id"),
                    TourId = G(d, "TourId"),
                    TourTitle = t == null ? "—" : Pick(t.Title),
                    CoverImageUrl = t?.CoverImageUrl,
                    StartDate = date?.StartDate,
                    EndDate = date == null || t == null ? null : date.StartDate.AddDays(Math.Max(0, t.DurationDays - 1)),
                    AdultCount = ad,
                    ChildCount = ch,
                    TotalPrice = total,
                    Status = st,
                    CreatedAt = created,
                    CanCancel = st != ReservationStatus.Cancelled && date != null && date.StartDate.Date > DateTime.Today
                });
            }
            return View(list.OrderByDescending(x => x.CreatedAt).ToList());
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string tourId, string tourDateId, int adultCount, int childCount)
        {
            var back = RedirectToAction("Details", "Tour", new { area = "", id = tourId });

            if (string.IsNullOrEmpty(tourId) || string.IsNullOrEmpty(tourDateId) || adultCount < 1 || childCount < 0 || adultCount + childCount > 50)
            { TempData["ResError"] = L["Res_InvalidInput"].Value; return back; }

            // Kullanıcıya doğru mesajı verebilmek için ön kontrol 
            var tour = (await _tours.GetAllAsync(new TourFilterDto { IsActive = true })).FirstOrDefault(t => t.Id == tourId);
            var date = tour?.TourDates?.FirstOrDefault(d => d.Id == tourDateId);
            if (date == null) { TempData["ResError"] = L["Res_InvalidInput"].Value; return back; }
            if (date.StartDate.Date < DateTime.Today) { TempData["ResError"] = L["Res_PastDate"].Value; return back; }
            if (date.RemainingQuota < adultCount + childCount) { TempData["ResError"] = L["Res_NoQuota"].Value; return back; }

            try
            {
                await _reservation.CreateAsync(new CreateReservation
                {
                    TourId = tourId,
                    TourDateId = tourDateId,
                    AdultCount = adultCount,
                    ChildCount = childCount
                }, UserId);
            }
            catch (Exception)
            {
                TempData["ResError"] = L["Res_Failed"].Value;   // yarış durumunda kontenjan dolmuşsa da buraya düşer
                return back;
            }

            TempData["ResOk"] = L["Res_Success"].Value;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(string id)
        {
            var doc = (await _db.GetCollection<BsonDocument>(_s.ReservationCollectionName)
                .Find(FilterDefinition<BsonDocument>.Empty).ToListAsync())
                .FirstOrDefault(d => (G(d, "_id") is "" ? G(d, "Id") : G(d, "_id")) == id);

            // sadece kendi rezervasyonunu iptal edebilir
            if (doc == null || G(doc, "UserId") != UserId) return NotFound();

            Enum.TryParse<ReservationStatus>(G(doc, "Status"), true, out var st);
            var tour = (await _tours.GetAllAsync(new TourFilterDto())).FirstOrDefault(t => t.Id == G(doc, "TourId"));
            var date = tour?.TourDates?.FirstOrDefault(x => x.Id == G(doc, "TourDateId"));

            if (st == ReservationStatus.Cancelled || date == null || date.StartDate.Date <= DateTime.Today)
            { TempData["ResError"] = L["Res_CancelNotAllowed"].Value; return RedirectToAction(nameof(Index)); }

            if (await _reservation.CancelAsync(id))
                TempData["ResOk"] = L["Res_Cancelled"].Value;
            else
                TempData["ResError"] = L["Res_CancelNotAllowed"].Value;

            return RedirectToAction(nameof(Index));
        }
    }
}
