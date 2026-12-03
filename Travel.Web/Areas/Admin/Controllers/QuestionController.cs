using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.Helpers;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class QuestionController(IQuestionService _service, ITourService _tours) : BaseAdminController
    {
        public async Task<IActionResult> Index([FromQuery] QuestionFilter filter)
        {
            var list = await _service.GetAllAsync(filter);
            var all = await _service.GetAllAsync(new QuestionFilter { Status = QuestionStatus.All });

            ViewBag.Filter = filter;
            ViewBag.Total = all.Count;
            ViewBag.Pending = all.Count(q => !q.IsAnswered);
            ViewBag.Answered = all.Count(q => q.IsAnswered);
            ViewBag.TourItems = (await _tours.GetAllAsync())
                .Select(t => new SelectListItem(t.Title.GetLocalized("tr"), t.Id)).ToList();

            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Answer(AnswerQuestion dto, string? returnUrl)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                return Back(returnUrl);
            }

            if (await _service.AnswerAsync(dto)) TempData["Success"] = "Cevap kaydedildi, tur sayfasında kullanıcıya gösterilecek.";
            else TempData["Error"] = "Soru bulunamadı.";
            return Back(returnUrl);
        }

        private IActionResult Back(string? returnUrl)
            => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? LocalRedirect(returnUrl)
                : RedirectToAction(nameof(Index));
    }
}

