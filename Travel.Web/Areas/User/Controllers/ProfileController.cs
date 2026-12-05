using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Travel.Web.Services.UiServices;

namespace Travel.Web.Areas.User.Controllers
{
    public class ProfileController(IUserDashboardService _service) : BaseUserController
    {
        public async Task<IActionResult> Index()
        {
            var vm = await _service.GetAsync(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            vm.UserName = User.Identity?.Name ?? "";
            return View(vm);
        }
    }
}
