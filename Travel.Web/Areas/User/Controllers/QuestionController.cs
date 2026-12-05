using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Security.Claims;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.QuestionServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.User.Controllers
{
    public class QuestionController(IQuestionService _questions,ITourService _tours,IValidator<UserQuestionVm> _validator, IStringLocalizer<SharedResource>L) : BaseUserController
    {
        string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        static string Pick(IDictionary<string, string>? d)
        {
            if (d == null || d.Count == 0) return "";
            var lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            foreach (var k in new[] { lang, "tr", "en" })
                if (d.TryGetValue(k, out var v) && !string.IsNullOrWhiteSpace(v)) return v;
            return d.Values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? "";
        }

        string ErrorText(QuestionError e) => e switch
        {
            QuestionError.TourNotFound => L["Qn_TourNotFound"],
            QuestionError.Forbidden => L["Qn_NotAllowed"],
            _ => L["Qn_Failed"]
        };

        IActionResult BackToTour(string tourId) =>
            Redirect(Url.Action("Details", "Tour", new { area = "", id = tourId }) + "#qa");

        public async Task<IActionResult> Index()
        {
            var mine = await _questions.GetByUserAsync(UserId);
            var tours = (await _tours.GetAllAsync(new TourFilterDto())).ToDictionary(t => t.Id);

            var list = mine.Select(q => new UserQuestionListVm
            {
                Id = q.Id,
                TourId = q.TourId,
                TourTitle = tours.TryGetValue(q.TourId, out var t) ? Pick(t.Title) : "",
                QuestionText = q.QuestionText,
                AnswerText = q.AnswerText,
                CreatedAt = q.CreatedAt
            }).ToList();
            return View(list);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string tourId, string? questionText)
        {
            var model = new UserQuestionVm { TourId = tourId, UserId = UserId, QuestionText = (questionText ?? "").Trim() };
            var v = await _validator.ValidateAsync(model);
            if (!v.IsValid) { TempData["QnError"] = v.Errors[0].ErrorMessage; return BackToTour(tourId); }

            var ok = await _questions.CreateAsync(
                new CreateQuestion { TourId = tourId, QuestionText = model.QuestionText }, UserId);

            if (ok) TempData["QnOk"] = L["Qn_Created"].Value;
            else TempData["QnError"] = L["Qn_Failed"].Value;

            return BackToTour(tourId);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var r = await _questions.DeleteAsync(id, UserId);
            if (r.Success) TempData["QnOk"] = L["Qn_Deleted"].Value; else TempData["QnError"] = ErrorText(r.Error);
            return RedirectToAction(nameof(Index));
        }
    }
}
