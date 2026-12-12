
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class HouseController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly ICategoryService _categoryService;
        private readonly ICityService _cityService;

        public HouseController(IHouseService houseService,ICategoryService categoryService,ICityService cityService)
        {
            _houseService = houseService;
            _categoryService = categoryService;
            _cityService = cityService;
        }

        public IActionResult CreateHouse()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
        {
            await _houseService.CreateHouseAsync(createHouseDto);
            return RedirectToAction("HouseList");
        }

        public async Task<IActionResult> HouseList()
        {
            var houses = await _houseService.GetAllHousesAsync();

            var categories = await _categoryService.GetAllCategoriesAsync();
            var cities = await _cityService.GetAllCitiesAsync();

            ViewBag.CategoryNames = categories.ToDictionary(x => x.CategoryId,x => x.CategoryName);
            ViewBag.CityNames = cities.ToDictionary(x => x.CityId,x => x.CityName);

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

            var categories = await _categoryService.GetAllCategoriesAsync();
            var cities = await _cityService.GetAllCitiesAsync();

            ViewBag.Categories = categories;
            ViewBag.Cities = cities;

            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _categoryService.GetAllCategoriesAsync();
                var cities = await _cityService.GetAllCitiesAsync();

                ViewBag.Categories = categories;
                ViewBag.Cities = cities;

                return View(updateHouseDto);
            }

            await _houseService.UpdateHouseAsycn(updateHouseDto);

            return RedirectToAction(nameof(HouseList));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteHouse(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest();

            await _houseService.DeleteHouseAsync(id);

            return RedirectToAction(nameof(HouseList));
        }

    }
}
