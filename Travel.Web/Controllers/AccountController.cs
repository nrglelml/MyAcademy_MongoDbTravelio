using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using System.Threading.Tasks;
using Travel.Web.DTOs.UserDtos;
using Travel.Web.Services.UserServices;

namespace Travel.Web.Controllers
{
    public class AccountController(IUserService _userService, IStringLocalizer<SharedResource> L) : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginDto { ReturnUrl = returnUrl });
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if(!ModelState.IsValid) return View(dto);
            var user= await _userService.ValidateLoginAsync(dto);
            if (user == null)
            {
                ModelState.AddModelError("", L["Auth_InvalidCredentials"]);
                return View(dto);
            }
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier,user.Id),
                new(ClaimTypes.Name,user.FullName), 
                new(ClaimTypes.Email,user.Email),
                new(ClaimTypes.Role,user.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
            if (!string.IsNullOrEmpty(dto.ReturnUrl) && Url.IsLocalUrl(dto.ReturnUrl))
            {
                return Redirect(dto.ReturnUrl);
            }
            return user.Role == "Admin"
                ? RedirectToAction("Index", "Home", new { area = "Admin" })
                : RedirectToAction("Index", "Home");

        }

        [HttpGet]
        public IActionResult Register() => View(new RegisterDto());

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            var user = await _userService.RegisterAsync(dto);
            if (user == null)
            {
                ModelState.AddModelError("", L["Auth_EmailTaken"]);
                return View(dto);
            }
            TempData["Success"] = L["Auth_Registered"].Value;
            return RedirectToAction(nameof(Login));
        }



        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied() => View();




    }
}
