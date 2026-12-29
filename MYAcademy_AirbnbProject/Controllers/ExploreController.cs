using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ExploreDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ExploreController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IDistrictService _districtService;
        private readonly ICategoryService _categoryService;
        private readonly IAmenityService _amenityService;
        private readonly IReservationService _reservationService;
        private readonly IReviewService _reviewService;

        public ExploreController(IHouseService houseService,IDistrictService districtService,ICategoryService categoryService,IAmenityService amenityService, IReservationService reservationService,IReviewService reviewService)
        {
            _houseService = houseService;
            _districtService = districtService;
            _categoryService = categoryService;
            _amenityService = amenityService;
            _reservationService = reservationService;
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> Stays(
            string? districtId,
            string? categoryId,
            decimal? minPrice,
            decimal? maxPrice,
            int? guestCount,
            DateTime? checkInDate,
            DateTime? checkOutDate,
            double? minRating,
            List<string>? amenityIds,
            string sortBy = "newest")
        {
            var housesTask = _houseService.GetAllHousesAsync();
            var districtsTask = _districtService.GetAllDistrictsAsync();
            var categoriesTask = _categoryService.GetAllCategoriesAsync();
            var amenitiesTask = _amenityService.GetActiveAmenitiesAsync();
            var reservationsTask = _reservationService.GetAllReservationsAsync();
            var reviewsTask = _reviewService.GetAllReviewsAsync();

            await Task.WhenAll(housesTask,districtsTask,categoriesTask, amenitiesTask,reservationsTask,reviewsTask);

            var houses = housesTask.Result.Where(x => x.IsActive && x.IsPublished).ToList();
            var districts = districtsTask.Result.Where(x => x.IsActive).ToList();
            var categories = categoriesTask.Result.Where(x => x.IsActive).ToList();
            var amenities = amenitiesTask.Result;
            var reservations = reservationsTask.Result;
            var reviews = reviewsTask.Result.Where(x => x.IsActive && x.Status == "Onaylandı").ToList();
            var ratings = reviews.GroupBy(x => x.HouseId).ToDictionary(x => x.Key,x => x.Average(r => r.Rating));

            if (!string.IsNullOrWhiteSpace(districtId))
                houses = houses.Where(x => x.DistrictId == districtId).ToList();

            if (!string.IsNullOrWhiteSpace(categoryId))
                houses = houses.Where(x => x.CategoryId == categoryId).ToList();

            if (minPrice.HasValue)
                houses = houses.Where(x => x.PricePerNight >= minPrice.Value).ToList();

            if (maxPrice.HasValue)
                houses = houses.Where(x => x.PricePerNight <= maxPrice.Value).ToList();

            if (guestCount.HasValue && guestCount.Value > 0)
                houses = houses.Where(x => x.GuestCapacity >= guestCount.Value).ToList();

            if (amenityIds != null && amenityIds.Any())
                houses = houses.Where(x => amenityIds.All(id =>x.AmenityIds != null &&x.AmenityIds.Contains(id))).ToList();

            if (minRating.HasValue)
                houses = houses.Where(x =>ratings.ContainsKey(x.HouseId) && ratings[x.HouseId] >= minRating.Value).ToList();

            if (checkInDate.HasValue &&checkOutDate.HasValue && checkOutDate.Value.Date > checkInDate.Value.Date)
            {
                var checkIn = checkInDate.Value.Date;
                var checkOut = checkOutDate.Value.Date;

                houses = houses.Where(house => !reservations.Any(reservation =>
                        reservation.HouseId == house.HouseId &&
                        reservation.ReservationStatus != "Cancelled" &&
                        reservation.CheckInDate.Date < checkOut &&
                        reservation.CheckOutDate.Date > checkIn
                    )).ToList();
            }

            houses = sortBy switch
            {
                "priceAsc" => houses.OrderBy(x => x.PricePerNight).ToList(),
                "priceDesc" => houses.OrderByDescending(x => x.PricePerNight).ToList(),
                "rating" => houses.OrderByDescending(x =>ratings.ContainsKey(x.HouseId)? ratings[x.HouseId]: 0).ToList(),_ => houses.OrderByDescending(x => x.CreatedDate).ToList()
            };

            var model = new ExploreViewModel
            {
                Houses = houses,
                Districts = districts,
                Categories = categories,
                Amenities = amenities,
                HouseRatings = ratings,

                DistrictId = districtId,
                CategoryId = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                GuestCount = guestCount,
                CheckInDate = checkInDate,
                CheckOutDate = checkOutDate,
                MinRating = minRating,
                SelectedAmenityIds = amenityIds ?? new List<string>(),
                SortBy = sortBy,

                TotalHouseCount = houses.Count
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> HouseDetail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var house = await _houseService.GetByIdHousesAsync(id);

            if (house == null || !house.IsActive || !house.IsPublished)
                return NotFound();

            var districtTask = _districtService.GetByIdDistrictAsync(house.DistrictId);
            var categoryTask = _categoryService.GetByIdCategoryAsync(house.CategoryId);
            var amenitiesTask = _amenityService.GetActiveAmenitiesAsync();
            var reviewsTask = _reviewService.GetAllReviewsWithAppUsersAsync();
            var housesTask = _houseService.GetAllHousesAsync();

            await Task.WhenAll(districtTask,categoryTask, amenitiesTask,reviewsTask,housesTask);

            var reviews = reviewsTask.Result.Where(x => x.HouseId == house.HouseId &&x.IsActive &&x.Status == "Onaylandı").OrderByDescending(x => x.CreatedDate).ToList();
            var averageRating = reviews.Any()? Math.Round(reviews.Average(x => x.Rating), 1): 0;
            var amenities = amenitiesTask.Result.Where(x => house.AmenityIds.Contains(x.AmenityId)).ToList();
            var similarHouses = housesTask.Result.Where(x => x.HouseId != house.HouseId &&x.IsActive &&x.IsPublished &&(x.CategoryId == house.CategoryId || x.DistrictId == house.DistrictId)).Take(4).ToList();

            var model = new HouseDetailViewModel
            {
                House = house,
                District = districtTask.Result,
                Category = categoryTask.Result,
                Amenities = amenities,
                Reviews = reviews,
                SimilarHouses = similarHouses,
                AverageRating = averageRating,
                ReviewCount = reviews.Count
            };

            return View(model);
        }

    }
}