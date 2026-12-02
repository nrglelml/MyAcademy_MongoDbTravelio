using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
