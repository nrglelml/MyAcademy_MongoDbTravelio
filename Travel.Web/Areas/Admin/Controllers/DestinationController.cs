using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class DestinationController : BaseAdminController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
