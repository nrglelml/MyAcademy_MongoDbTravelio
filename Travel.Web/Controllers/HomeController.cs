using Microsoft.AspNetCore.Mvc;
using Travel.Web.Services.UiServices;

namespace Travel.Web.Controllers
{
    public class HomeController(IHomeService _home) : Controller
    {
        public async Task<IActionResult> Index() => View(await _home.GetAsync());
    }
}
