using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AmenityController : Controller
    {
        private readonly IAmenityService _amenityService;

        public AmenityController(IAmenityService amenityService)
        {
            _amenityService = amenityService;
        }

        [HttpGet]
        public IActionResult CreateAmenity()
        {
            return View(new CreateAmenityDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
        {
            if (!ModelState.IsValid)
                return View(createAmenityDto);

            await _amenityService.CreateAmenityAsync(createAmenityDto);
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpGet]
        public async Task<IActionResult> AmenityList()
        {
            var values = await _amenityService.GetAllAmenitiesAsync();
            return View(values);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateAmenity(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var value = await _amenityService.GetByIdAmenityAsync(id);
            if (value == null)
                return NotFound();

            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
        {
            if (!ModelState.IsValid)
                return View(updateAmenityDto);

            await _amenityService.UpdateAmenityAsync(updateAmenityDto);
            return RedirectToAction(nameof(AmenityList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAmenity(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            await _amenityService.DeleteAmenityAsync(id);
            return RedirectToAction(nameof(AmenityList));
        }
    }
}
