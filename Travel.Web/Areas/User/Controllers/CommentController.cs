using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Globalization;
using System.Security.Claims;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Entities;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.User.Controllers
{
    //public class CommentController(IMongoDatabase _db, ICommentService _comment, ITourService _tours, IStringLocalizer<SharedResource> L) : BaseUserController
    //{
    //    string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    //    static string G(BsonDocument d, string name)
    //    {
    //        var camel = char.ToLowerInvariant(name[0]) + name[1..];
    //        var v = d.Contains(name) ? d[name] : d.Contains(camel) ? d[camel] : BsonNull.Value;
    //        return v.IsBsonNull ? "" : v.ToString()!;
    //    }
    //    static string Pick(IDictionary<string, string>? d)
    //    {
    //        if (d == null || d.Count == 0) return "";
    //        var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
    //        foreach (var k in new[] { lang, "tr", "en" })
    //            if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
    //        return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
    //    }
    //    public async Task<IActionResult> Index()
    //    {
    //        var docs = await _db.GetCollection<BsonDocument>("Comments").Find(FilterDefinition<BsonDocument>.Empty).ToListAsync();
    //        var mine=docs.Where(d => G(d, "UserId") == UserId).ToList();
    //        var tours = (await _tours.GetAllAsync(new TourFilterDto())).ToDictionary(t => t.Id);
    //        var list = new List<UserCommentVm>();
    //        foreach (var d in mine)
    //        {
    //            tours.TryGetValue(G(d, "TourId"), out var t);
    //            var date= t?.TourDates?.FirstOrDefault(x=>x.Id == G(d, "TourDateId"));
    //            var created = d.Contains("CreatedAt") && d["CreatedAt"].IsValidDateTime ? d["CreatedAt"].ToLocalTime() : DateTime.MinValue;
    //            list.Add(new UserCommentVm
    //            {
    //                TourId = G(d, "TourId"),
    //                UserId = G(d, "UserId"),
    //                UserFullName = G(d, "UserFullName"),
    //                Rating = d.Contains("Rating") && d["Rating"].IsInt32 ? d["Rating"].AsInt32 : 0,
    //                Content = G(d, "Content"),
    //                CreatedAt = created
    //            });
    //        }
    //        return View(list.OrderByDescending(x => x.CreatedAt).ToList());
    //    }
    //    [HttpPost,ValidateAntiForgeryToken]
    //    public async Task<IActionResult> Create(string tourId, string tourDateId,UserCommentVm model)
    //    {
    //        var back = RedirectToAction("Details", "Tour", new { area = "", id = tourId });

    //        if (string.IsNullOrEmpty(tourId) || string.IsNullOrEmpty(tourDateId) || model.Rating < 1 || model.Rating > 5)
    //        { TempData["ResError"] = L["Res_InvalidInput"].Value; return back; }


    //        var tour = (await _tours.GetAllAsync(new TourFilterDto { IsActive = true })).FirstOrDefault(t => t.Id == tourId);
    //        var date = tour?.TourDates?.FirstOrDefault(d => d.Id == tourDateId);
    //        if (date == null) { TempData["ResError"] = L["Res_InvalidInput"].Value; return back; }
    //        if (date.StartDate.Date < DateTime.Today) { TempData["ResError"] = L["Res_PastDate"].Value; return back; }
    //        if (date.RemainingQuota < adultCount + childCount) { TempData["ResError"] = L["Res_NoQuota"].Value; return back; }

    //        try
    //        {
    //            await _
    //        }
    //        var doc = new BsonDocument
    //        {
    //            { "TourId", model.TourId },
    //            { "UserId", UserId },
    //            { "UserFullName", model.UserFullName },
    //            { "Rating", model.Rating },
    //            { "Content", model.Content },
    //            { "CreatedAt", DateTime.UtcNow }
    //        };
    //        await _db.GetCollection<BsonDocument>("Comments").InsertOneAsync(doc);
    //        return RedirectToAction(nameof(Index));
    //    }
    //    public async Task<IActionResult> Delete(string id)
    //    {
    //        if (string.IsNullOrWhiteSpace(id)) return BadRequest();
    //        var filter = Builders<BsonDocument>.Filter.Eq("_id", id) & Builders<BsonDocument>.Filter.Eq("UserId", UserId);
    //        var result = await _db.GetCollection<BsonDocument>("Comments").DeleteOneAsync(filter);
    //        if (result.DeletedCount == 0) return NotFound();
    //        return RedirectToAction(nameof(Index));
    //    }
    //}
}
