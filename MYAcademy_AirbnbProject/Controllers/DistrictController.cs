
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DistrictController : Controller
    {
        private readonly IDistrictService _districtService;
        private readonly ICityService _cityService;

        public DistrictController(
            IDistrictService districtService,
            ICityService cityService)
        {
            _districtService = districtService;
            _cityService = cityService;
        }

        public async Task<IActionResult> DistrictList()
        {
            var dashboard = await _districtService.GetDistrictDashboardAsync();

            ViewBag.Cities = await _cityService.GetAllCitiesAsync();

            return View(dashboard);
        }

        [HttpGet]
        public async Task<IActionResult> GetDistrict(string id)
        {
            var district = await _districtService.GetByIdDistrictAsync(id);

            if (district == null)
                return NotFound();

            return Json(district);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDistrictDto dto)
        {
            try
            {
                await _districtService.CreateDistrictAsync(dto);

                TempData["SuccessMessage"] = "Bölge başarıyla eklendi.";

                return RedirectToAction(nameof(DistrictList));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bölge eklenirken hata oluştu: " + ex.Message;

                return RedirectToAction(nameof(DistrictList));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateDistrictDto dto)
        {
            try
            {
                await _districtService.UpdateDistrictAsync(dto);

                TempData["SuccessMessage"] = "Bölge bilgileri başarıyla güncellendi.";

                return RedirectToAction(nameof(DistrictList));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Bölge güncellenirken hata oluştu: " + ex.Message;

                return RedirectToAction(nameof(DistrictList));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                await _districtService.DeleteDistrictAsync(id);
                TempData["Success"] = "Bölge başarıyla silindi.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            await _districtService.ToggleDistrictStatusAsync(id);

            TempData["Success"] = "Bölge durumu güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(string id)
        {
            await _districtService.ToggleDistrictFeaturedAsync(id);

            TempData["Success"] = "Vitrin durumu güncellendi.";

            return RedirectToAction(nameof(Index));
        }
    }
}
