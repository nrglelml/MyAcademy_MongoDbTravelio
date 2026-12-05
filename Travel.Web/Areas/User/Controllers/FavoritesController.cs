using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.User.Controllers
{
    public class FavoritesController : BaseUserController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
