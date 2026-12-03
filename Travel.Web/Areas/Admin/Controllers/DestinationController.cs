using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class DestinationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
