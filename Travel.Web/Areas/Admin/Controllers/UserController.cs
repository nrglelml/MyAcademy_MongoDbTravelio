using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Travel.Web.Areas.Admin.Models;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class UserController : BaseAdminController
    {
        private readonly IMongoCollection<AppUser> _users;
        private readonly IMongoCollection<Reservation> _reservations;

        public UserController(IMongoDatabase db, IDatabaseSettings s)
        {
            _users = db.GetCollection<AppUser>(s.UserCollectionName);
            _reservations = db.GetCollection<Reservation>(s.ReservationCollectionName);
        }

        public async Task<IActionResult> Index(string? search, string? role)
        {
            var fb = Builders<AppUser>.Filter;
            var filters = new List<FilterDefinition<AppUser>>();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var rx = new BsonRegularExpression(Regex.Escape(search.Trim()), "i");
                filters.Add(fb.Or(fb.Regex(u => u.FullName, rx), fb.Regex(u => u.Email, rx)));
            }
            if (!string.IsNullOrEmpty(role)) filters.Add(fb.Eq(u => u.Role, role));

            var users = await _users.Find(filters.Count > 0 ? fb.And(filters) : fb.Empty)
                                    .SortByDescending(u => u.CreatedAt).ToListAsync();

            // Kullanıcı başına rezervasyon sayısı
            var counts = (await _reservations.Find(_ => true).Project(r => r.UserId).ToListAsync())
                         .GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

            var all = await _users.Find(_ => true).Project(u => new { u.Role, u.CreatedAt }).ToListAsync();
            var monthStart = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            ViewBag.Search = search;
            ViewBag.Role = role;
            ViewBag.Total = all.Count;
            ViewBag.Admins = all.Count(u => u.Role == "Admin");
            ViewBag.NewThisMonth = all.Count(u => u.CreatedAt >= monthStart);

            return View(users.Select(u => new UserListItem
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Phone = u.Phone ?? "",
                Role = u.Role,
                CreatedAt = u.CreatedAt,
                ReservationCount = counts.GetValueOrDefault(u.Id)
            }).ToList());
        }
    }
}