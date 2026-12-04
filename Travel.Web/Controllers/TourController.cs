using Microsoft.AspNetCore.Mvc;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.UiServices;

namespace Travel.Web.Controllers
{
    public class TourController(ITourUiService _tour) : Controller
    {
        public async Task<IActionResult> Index(TourListQuery q) => View(await _tour.GetAsync(q));
    }
}

