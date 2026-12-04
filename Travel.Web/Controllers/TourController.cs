using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.UiServices;

namespace Travel.Web.Controllers
{
    public class TourController(ITourUiService _tour,ITourDetailUiService _detail) : Controller
    {
        public async Task<IActionResult> Index(TourListQuery q) => View(await _tour.GetAsync(q));

        public async Task<IActionResult> Details(string id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var vm = await _detail.GetAsync(id, userId);
            return vm == null ? NotFound() : View(vm);
        }
    }
}

