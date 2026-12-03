using AutoMapper;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.CategoryDtos;
using Travel.Web.Services.CategoryServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class CategoryController(ICategoryService _service, IMapper _mapper) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var categories = await _service.GetAllAsync();
            return View(categories);
        }
        [HttpGet]
        public IActionResult Create() => View(new CreateCategory());
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategory dto)
        {
            if (!ModelState.IsValid) return View(dto);

            dto.Name = Clean(dto.Name);
            await _service.CreateAsync(dto);

            TempData["Success"] = "Kategori eklendi.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(string id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null) return NotFound();

            return View(_mapper.Map<UpdateCategory>(category));
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateCategory dto)
        {
            if (!ModelState.IsValid) return View(dto);

            dto.Name = Clean(dto.Name);
            await _service.UpdateAsync(dto);

            TempData["Success"] = "Kategori güncellendi.";
            return RedirectToAction(nameof(Index));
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

            if (deleted) TempData["Success"] = "Kategori silindi.";
            else TempData["Error"] = "Bu kategoriye bağlı turlar var, silinemez. İstersen pasif yapabilirsin.";

            return RedirectToAction(nameof(Index));
        }

        // Boş bırakılan dilleri veritabanına yazma
        private static Dictionary<string, string> Clean(Dictionary<string, string> name)
            => name.Where(x => !string.IsNullOrWhiteSpace(x.Value))
                   .ToDictionary(x => x.Key, x => x.Value.Trim());
    }
}
