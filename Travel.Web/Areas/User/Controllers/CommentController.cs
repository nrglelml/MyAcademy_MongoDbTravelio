using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.User.Controllers
{
    public class CommentController : BaseUserController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
