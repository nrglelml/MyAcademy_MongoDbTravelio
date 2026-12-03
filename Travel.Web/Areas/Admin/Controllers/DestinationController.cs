using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.Services.DestinationServices;

namespace Travel.Web.Areas.Admin.Controllers
{
    public class DestinationController(IDestinationService _service,IMapper _mapper) : BaseAdminController
    {
        public async Task<IActionResult> Index()
        {
            var destinations = await _service.GetAllAsync();
            return View(destinations);
        }
        [HttpGet]
        public IActionResult Create() => View(new CreateDestination());
        [HttpPost]
        public async Task<IActionResult> Create(CreateDestination dto)
        {
            if (!ModelState.IsValid) return View(dto);

            dto.Name = Clean(dto.Name);
            await _service.CreateAsync(dto);

            TempData["Success"] = "Yer eklendi.";
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(string id)
        {
            var destination = await _service.GetByIdAsync(id);
            if (destination == null) return NotFound();

            return View(_mapper.Map<UpdateDestination>(destination));
        }
        [HttpPost]
        public async Task<IActionResult> Update(UpdateDestination dto)
        {
            if (!ModelState.IsValid) return View(dto);

            dto.Name = Clean(dto.Name);
            await _service.UpdateAsync(dto);

            TempData["Success"] = "Yer güncellendi.";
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

            if (deleted) TempData["Success"] = "Yer silindi.";
            else TempData["Error"] = "Bu yere bağlı turlar var, silinemez. İstersen pasif yapabilirsin.";

            return RedirectToAction(nameof(Index));
        }

        // Boş bırakılan dilleri veritabanına yazma
        private static Dictionary<string, string> Clean(Dictionary<string, string> name)
            => name.Where(x => !string.IsNullOrWhiteSpace(x.Value))
                   .ToDictionary(x => x.Key, x => x.Value.Trim());
    }
}
