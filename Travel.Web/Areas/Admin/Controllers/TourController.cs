using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class TourController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
