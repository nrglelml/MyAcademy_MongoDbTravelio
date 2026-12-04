using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Travel.Web.Entities;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class ContactController(IMongoDatabase _db) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var list = await _db.GetCollection<ContactMessages>("ContactMessages")
                .Find(FilterDefinition<ContactMessages>.Empty)
                .SortByDescending(x => x.CreatedAt).ToListAsync();
            return View(list);
        }
    }
}
