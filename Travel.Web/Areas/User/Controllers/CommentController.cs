using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Security.Claims;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Models.ViewModels;
using Travel.Web.Services.CommentServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.User.Controllers;


public class CommentController(
    ICommentService _comments,
    ITourService _tours,
    IValidator<UserCommentVm> _validator,
    IStringLocalizer<SharedResource> L) : BaseUserController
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

    string ErrorText(CommentError e) => e switch
    {
        CommentError.TourNotFound => L["Cm_TourNotFound"],
        CommentError.AlreadyReviewed => L["Cm_AlreadyReviewed"],
        CommentError.Forbidden => L["Cm_NotAllowed"],
        _ => L["Cm_Failed"]
    };

    IActionResult BackToTour(string tourId) =>
        Redirect(Url.Action("Details", "Tour", new { area = "", id = tourId }) + "#reviews");


    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var mine = await _comments.GetByUserAsync(UserId);
        var tours = (await _tours.GetAllAsync(new TourFilterDto())).ToDictionary(t => t.Id);
        var list = mine.Select(c => new UserCommentListVm
        {
            Id = c.Id,
            TourId = c.TourId,
            TourTitle = tours.TryGetValue(c.TourId, out var t) ? Pick(t.Title) : "—",
            Rating = c.Rating,
            Content = c.Content,
            CreatedAt = c.CreatedAt.ToLocalTime()
        }).ToList();
        return View(list);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string tourId, int rating, string? content)
    {
        var model = new UserCommentVm { TourId = tourId, UserId = UserId, Rating = rating, Content = (content ?? "").Trim() };
        var v = await _validator.ValidateAsync(model);
        if (!v.IsValid) { TempData["CmError"] = v.Errors[0].ErrorMessage; return BackToTour(tourId); }

        var r = await _comments.CreateAsync(model);
        if (r.Success) TempData["CmOk"] = L["Cm_Created"].Value; else TempData["CmError"] = ErrorText(r.Error);
        return BackToTour(tourId);
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(string id, int rating, string? content)
    {
        var existing = await _comments.GetByIdAsync(id);
        if (existing == null || existing.UserId != UserId) { TempData["CmError"] = L["Cm_NotAllowed"].Value; return RedirectToAction(nameof(Index)); }

        var model = new UserCommentVm { TourId = existing.TourId, UserId = UserId, Rating = rating, Content = (content ?? "").Trim() };
        var v = await _validator.ValidateAsync(model);
        if (!v.IsValid) { TempData["CmError"] = v.Errors[0].ErrorMessage; return RedirectToAction(nameof(Index)); }

        var r = await _comments.UpdateAsync(id, UserId, rating, model.Content);
        if (r.Success) TempData["CmOk"] = L["Cm_Updated"].Value; else TempData["CmError"] = ErrorText(r.Error);
        return RedirectToAction(nameof(Index));
    }


    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var r = await _comments.DeleteAsync(id, UserId);
        if (r.Success) TempData["CmOk"] = L["Cm_Deleted"].Value; else TempData["CmError"] = ErrorText(r.Error);
        return RedirectToAction(nameof(Index));
    }
}