using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Helpers;
using Travel.Web.Services.CategoryServices;
using Travel.Web.Services.DestinationServices;
using Travel.Web.Services.ImageServices;
using Travel.Web.Services.TourServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class TourController(ITourServices _service, ICategoryService _categories,
        IDestinationService _destinations, IMapper _mapper,IImageService _images) : BaseAdminController
    {
        public async Task<IActionResult> Index([FromQuery] TourFilterDto filter)
        {
            var tours = await _service.GetAllAsync(filter);
            var all = await _service.GetAllAsync();

            ViewBag.Filter = filter;
            ViewBag.Total = all.Count;
            ViewBag.Active = all.Count(t => t.IsActive);
            ViewBag.Passive = all.Count(t => !t.IsActive);
            ViewBag.FreeQuota = all.Sum(t => t.TourDates.Sum(d => d.RemainingQuota));

            await FillLists(null, null, includeAll: true);
            return View(tours);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await FillLists(null, null);
            return View(new CreateTour
            {
                TourDates = new() { new TourDateDto() },
                DayPrograms = new() { new DayProgramDto() }
            });
        }

        [HttpPost]
        [RequestSizeLimit(60_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 60_000_000)]
        public async Task<IActionResult> Create(CreateTour dto)
        {
            Prepare(dto);
            if (ModelState.IsValid)
            {
                try
                {
                    await ApplyImages(dto);
                    await _service.CreateAsync(dto);
                    TempData["Success"] = "Tur eklendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            }

            await FillLists(dto.CategoryId, dto.DestinationId);
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> Update(string id)
        {
            var tour = await _service.GetByIdAsync(id);
            if (tour == null) return NotFound();

            await FillLists(tour.CategoryId, tour.DestinationId);
            return View(_mapper.Map<UpdateTour>(tour));
        }
        [HttpPost]
        [RequestSizeLimit(60_000_000)]
        [RequestFormLimits(MultipartBodyLengthLimit = 60_000_000)]
        public async Task<IActionResult> Update(UpdateTour dto)
        {
            Prepare(dto);
            if (ModelState.IsValid)
            {
                try
                {
                    await ApplyImages(dto);
                    await _service.UpdateAsync(dto);
                    TempData["Success"] = "Tur güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            }

            await FillLists(dto.CategoryId, dto.DestinationId);
            return View(dto);
        }


        [HttpPost]
        public async Task<IActionResult> ToggleActive(string id)
        {
            await _service.ToggleActiveAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (deleted) TempData["Success"] = "Tur silindi.";
            else TempData["Error"] = "Bu tura ait aktif rezervasyonlar var, silinemez. İstersen pasif yapabilirsin.";
            return RedirectToAction(nameof(Index));
        }



        private async Task ApplyImages(CreateTour dto)
        {
            if (dto.CoverFile is { Length: > 0 })
                dto.CoverImageUrl = await _images.SaveAsync(dto.CoverFile, "tours");

            foreach (var f in dto.GalleryFiles.Where(f => f.Length > 0))
                dto.GalleryImages.Add(await _images.SaveAsync(f, "tours"));
        }
        private async Task FillLists(string? categoryId, string? destinationId, bool includeAll = false)
        {
            var cats = await _categories.GetAllAsync();
            var dests = await _destinations.GetAllAsync();

            ViewBag.CategoryItems = cats
                .Where(c => includeAll || c.IsActive || c.Id == categoryId)
                .Select(c => new SelectListItem(c.Name.GetLocalized("tr"), c.Id))
                .ToList();

            ViewBag.DestinationItems = dests
                .Where(d => includeAll || d.IsActive || d.Id == destinationId)
                .Select(d => new SelectListItem(d.Name.GetLocalized("tr"), d.Id))
                .ToList();
        }

        // Boş dilleri ve boş satırları veritabanına yazma
        private static void Prepare(CreateTour dto)
        {
            dto.Title = Clean(dto.Title);
            dto.Description = Clean(dto.Description);
            dto.Features = dto.Features.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
            dto.GalleryImages = dto.GalleryImages.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();
        }

        private static Dictionary<string, string> Clean(Dictionary<string, string>? d)
            => (d ?? new()).Where(x => !string.IsNullOrWhiteSpace(x.Value))
                           .ToDictionary(x => x.Key, x => x.Value.Trim());
    }
}
