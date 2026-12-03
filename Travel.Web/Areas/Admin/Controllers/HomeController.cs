using Microsoft.AspNetCore.Mvc;
using Travel.Web.Services.DashboardServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class HomeController(IDashboardService _service) : BaseAdminController
    {
        public async Task<IActionResult> Index() => View(await _service.GetAsync());
    }
}
