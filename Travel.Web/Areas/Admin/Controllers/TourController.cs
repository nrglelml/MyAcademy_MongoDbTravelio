using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class TourController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
