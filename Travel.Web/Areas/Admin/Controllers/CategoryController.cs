using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
