using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Areas.Admin.Models;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Settings;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class CommentController : BaseAdminController
    {
        private readonly IMongoCollection<Comment> _comments;
        private readonly IMongoCollection<Tour> _tours;

        public CommentController(IMongoDatabase db, IDatabaseSettings s)
        {
            _comments = db.GetCollection<Comment>(s.CommentCollectionName);
            _tours = db.GetCollection<Tour>(s.TourCollectionName);
        }

        public async Task<IActionResult> Index(string? search, int? rating, string? tourId)
        {
            var fb = Builders<Comment>.Filter;
            var filters = new List<FilterDefinition<Comment>>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var rx = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
                filters.Add(fb.Or(fb.Regex(c => c.Content, rx), fb.Regex(c => c.UserFullName, rx)));
            }
            if (rating.HasValue) filters.Add(fb.Eq(c => c.Rating, rating.Value));
            if (!string.IsNullOrEmpty(tourId)) filters.Add(fb.Eq(c => c.TourId, tourId));

            var comments = await _comments.Find(filters.Count > 0 ? fb.And(filters) : fb.Empty)
                                          .SortByDescending(c => c.CreatedAt).ToListAsync();

            var tours = (await _tours.Find(_ => true).Project(t => new { t.Id, t.Title }).ToListAsync())
                        .ToDictionary(t => t.Id, t => t.Title.GetLocalized("tr"));

            var ratings = await _comments.Find(_ => true).Project(c => c.Rating).ToListAsync();

            ViewBag.Search = search;
            ViewBag.RatingFilter = rating;
            ViewBag.TourId = tourId;
            ViewBag.Total = ratings.Count;
            ViewBag.Average = ratings.Count == 0 ? 0 : Math.Round(ratings.Average(), 1);
            ViewBag.Low = ratings.Count(r => r <= 2);
            ViewBag.TourItems = tours.Select(t => new SelectListItem(t.Value, t.Key)).OrderBy(t => t.Text).ToList();

            return View(comments.Select(c => new CommentListItem
            {
                Id = c.Id,
                TourId = c.TourId,
                TourTitle = tours.GetValueOrDefault(c.TourId, "(silinmiş tur)"),
                UserFullName = c.UserFullName,
                Rating = c.Rating,
                Content = c.Content,
                CreatedAt = c.CreatedAt
            }).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id, string? returnUrl)
        {
            var res = await _comments.DeleteOneAsync(c => c.Id == id);
            if (res.DeletedCount == 1) TempData["Success"] = "Yorum silindi.";
            else TempData["Error"] = "Yorum bulunamadı.";

            return !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
        }
    }
}