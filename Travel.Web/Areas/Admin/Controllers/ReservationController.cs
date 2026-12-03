using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.Entities;
using Travel.Web.Helpers;
using Travel.Web.Services.ReservationServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class ReservationController(IReservationService _service,ITourService _tours) : BaseAdminController
    {
        public async Task<IActionResult> Index([FromQuery] ReservationFilter filter)
        {
            var list = await _service.GetAllAsync(filter);
            var all = await _service.GetAllAsync();

            ViewBag.Filter = filter;
            ViewBag.Total = all.Count;
            ViewBag.Pending = all.Count(r => r.Status == ReservationStatus.Pending);
            ViewBag.Confirmed = all.Count(r => r.Status == ReservationStatus.Confirmed);
            ViewBag.Cancelled = all.Count(r => r.Status == ReservationStatus.Cancelled);
            ViewBag.TourItems = (await _tours.GetAllAsync())
                .Select(t => new SelectListItem(t.Title.GetLocalized("tr"), t.Id))
                .ToList();

            return View(list);
        }
        [HttpPost]
        public async Task<IActionResult> Confirm(string id, string? returnUrl)
        {
            if (await _service.ConfirmAsync(id)) TempData["Success"] = "Rezervasyon onaylandı.";
            else TempData["Error"] = "Rezervasyon onaylanamadı, durumu değişmiş olabilir.";
            return Back(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(string id, string? returnUrl)
        {
            if (await _service.CancelAsync(id)) TempData["Success"] = "Rezervasyon iptal edildi, kontenjan geri verildi.";
            else TempData["Error"] = "Rezervasyon zaten iptal edilmiş.";
            return Back(returnUrl);
        }

        // İşlemden sonra kullanıcı aynı filtreli listeye dönsün
        private IActionResult Back(string? returnUrl)
            => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
    }
}
