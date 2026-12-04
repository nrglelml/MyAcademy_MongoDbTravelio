using Microsoft.AspNetCore.Mvc;
using Travel.Web.Services.UiServices;

namespace Travel.Web.Controllers
{
    public class DestinationController(IDestinationListService _dest) : Controller
    {
        public async Task<IActionResult> Index() => View(await _dest.GetAsync());
    }
}
