using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class ContactController(IMongoDatabase _db, IDatabaseSettings _s) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var list = await _db.GetCollection<ContactMessages>(_s.ContactMessagesCollectionName)
                .Find(FilterDefinition<ContactMessages>.Empty)
                .SortByDescending(x => x.CreatedAt).ToListAsync();
            return View(list);
        }
    }
}
