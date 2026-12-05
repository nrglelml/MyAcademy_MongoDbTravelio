using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.User.Controllers
{
    public class ProfileController : BaseUserController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
