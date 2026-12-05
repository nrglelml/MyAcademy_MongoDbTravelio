using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Travel.Web.Areas.User.Controllers
{
    [Area("User")]
    [Authorize]
    public abstract class BaseUserController : Controller
    {
    }
}
