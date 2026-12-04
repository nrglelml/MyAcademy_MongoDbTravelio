using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Controllers
{
    public class LanguageController : Controller
    {
        private static readonly string[] Supported = { "tr-TR", "en-US", "de-DE", "ru-RU" };

        [HttpGet]
        public IActionResult Set(string culture, string? returnUrl)
        {
            if (!Supported.Contains(culture))
                culture = "tr-TR";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax
                });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return Redirect("/");
        }
    }
}
