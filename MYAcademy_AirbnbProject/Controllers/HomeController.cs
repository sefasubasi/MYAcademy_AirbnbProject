using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Models;
using MYAcademy_AirbnbProject.Services.Abstract;
using System.Diagnostics;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly IReviewService _reviewService;
        private readonly ICategoryService _categoryService;

        public HomeController(
            IHouseService houseService,
            IDistrictService districtService,
            IReviewService reviewService,
            ICategoryService categoryService)
        {
            _houseService = houseService;
            _districtService = districtService;
            _reviewService = reviewService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> HomePage()
        {
            var housesTask = _houseService.GetAllHousesAsync();
            var districtsTask = _districtService.GetAllDistrictsAsync();
            var reviewsTask = _reviewService.GetAllReviewsWithAppUsersAsync();
            var averageRatingTask = _reviewService.GetAverageRatingAsync();
            var reviewCountTask = _reviewService.GetPublishedReviewCountAsync();
            var categoriesTask = _categoryService.GetAllCategoriesAsync();

            await Task.WhenAll(
                housesTask,
                districtsTask,
                reviewsTask,
                averageRatingTask,
                reviewCountTask,
                categoriesTask);

            var houses = (await housesTask)
                .Where(x => x.IsActive && x.IsPublished && x.IsFeatured)
                .OrderByDescending(x => x.CreatedDate)
                .Take(6)
                .ToList();

            var allActiveDistricts = (await districtsTask)
                .Where(x => x.IsActive)
                .OrderBy(x => x.CityName)
                .ThenBy(x => x.DistrictName)
                .ToList();

            // Arama combobox'ı için tüm aktif ilçeler
            ViewBag.Districts = allActiveDistricts;

            // Ana sayfada gösterilecek öne çıkan bölgeler
            var districts = allActiveDistricts
                .Where(x => x.IsFeatured)
                .OrderBy(x => x.FeaturedOrder)
                .Take(6)
                .ToList();


            var reviews = (await reviewsTask)
                .Where(x => x.IsActive && x.Status == "Onaylandı")
                .OrderByDescending(x => x.CreatedDate)
                .Take(6)
                .ToList();

            ViewBag.Categories = (await categoriesTask)
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryName)
                .ToList();

            var model = new HomePageViewModel
            {
                FeaturedHouses = houses,
                FeaturedDistricts = districts,
                Reviews = reviews,
                AverageRating = await averageRatingTask,
                PublishedReviewCount = await reviewCountTask
            };

            return View("HomePage", model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
