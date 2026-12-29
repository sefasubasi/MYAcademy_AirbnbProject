using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;


namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly ICityService _cityService;
        private readonly IAmenityService _amenityService;

        public HouseController(IHouseService houseService,ICategoryService categoryService,ICityService cityService,IAmenityService amenityService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _cityService = cityService;
            _amenityService = amenityService;
        }

        private async Task LoadHouseFormDataAsync()
        {
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Cities = await _cityService.GetAllCitiesAsync();
            ViewBag.Amenities = await _amenityService.GetActiveAmenitiesAsync();
        }

        [HttpGet]
        public async Task<IActionResult> CreateHouse()
        {
            await LoadHouseFormDataAsync();
            return View(new CreateHouseDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadHouseFormDataAsync();
                return View(createHouseDto);
            }

            createHouseDto.AmenityIds ??= new List<string>();
            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction(nameof(HouseList));
        }

        public async Task<IActionResult> HouseList()
        {
            var houses = await _houseService.GetAllHousesAsync();
            var categories = await _categoryService.GetAllCategoriesAsync();
            var cities = await _cityService.GetAllCitiesAsync();

            ViewBag.CategoryNames = categories.ToDictionary(x => x.CategoryId, x => x.CategoryName);
            ViewBag.CityNames = cities.ToDictionary(x => x.CityId, x => x.CityName);

            return View(houses);
        }

        [HttpGet]
        public async Task<IActionResult> UpdateHouse(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            var value = await _houseService.GetByIdHousesAsync(id);
            if (value == null)
                return NotFound();

            await LoadHouseFormDataAsync();
            return View(value);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                await LoadHouseFormDataAsync();

                var viewModel = new GetByIdHouseDto
                {
                    HouseId = updateHouseDto.HouseId,
                    Title = updateHouseDto.Title,
                    Description = updateHouseDto.Description,
                    CityId = updateHouseDto.CityId,
                    CategoryId = updateHouseDto.CategoryId,
                    DistrictId = updateHouseDto.DistrictId,
                    Address = updateHouseDto.Address,
                    PricePerNight = updateHouseDto.PricePerNight,
                    GuestCapacity = updateHouseDto.GuestCapacity,
                    BedroomCount = updateHouseDto.BedroomCount,
                    BedCount = updateHouseDto.BedCount,
                    BathroomCount = updateHouseDto.BathroomCount,
                    SquareMeters = updateHouseDto.SquareMeters,
                    ImageUrl = updateHouseDto.ImageUrl,
                    Images = updateHouseDto.Images ?? new List<string>(),
                    AmenityIds = updateHouseDto.AmenityIds ?? new List<string>(),
                    IsActive = updateHouseDto.IsActive,
                    IsPublished = updateHouseDto.IsPublished,
                    IsFeatured = updateHouseDto.IsFeatured,
                    CreatedDate = updateHouseDto.CreatedDate
                };

                return View(viewModel);
            }

            updateHouseDto.AmenityIds ??= new List<string>();
            await _houseService.UpdateHouseAsycn(updateHouseDto);
            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            await _houseService.DeleteHouseAsync(id);
            return RedirectToAction(nameof(HouseList));
        }
    }
}
