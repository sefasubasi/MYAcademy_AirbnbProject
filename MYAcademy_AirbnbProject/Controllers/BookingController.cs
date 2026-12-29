
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class BookingController : Controller
    {
        private readonly IHouseService _houseService;
        private readonly IReservationService _reservationService;

        public BookingController(IHouseService houseService,IReservationService reservationService)
        {
            _houseService = houseService;
            _reservationService = reservationService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(string houseId)
        {
            if (string.IsNullOrWhiteSpace(houseId))
                return NotFound();

            var house = await _houseService.GetByIdHousesAsync(houseId);

            if (house == null || !house.IsActive || !house.IsPublished)
                return NotFound();

            var model = new CreateGuestReservationDto
            {
                HouseId = house.HouseId,
                Country = "Türkiye",
                CheckInDate = DateTime.Today.AddDays(1),
                CheckOutDate = DateTime.Today.AddDays(2),
                GuestCount = 1
            };

            ViewBag.HouseTitle = house.Title;
            ViewBag.PricePerNight = house.PricePerNight;
            ViewBag.HouseImageUrl = house.ImageUrl;
            ViewBag.GuestCapacity = house.GuestCapacity;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateGuestReservationDto dto)
        {
            var house = await _houseService.GetByIdHousesAsync(dto.HouseId);

            if (house == null || !house.IsActive || !house.IsPublished)
                return NotFound();

            ViewBag.HouseTitle = house.Title;
            ViewBag.PricePerNight = house.PricePerNight;
            ViewBag.HouseImageUrl = house.ImageUrl;
            ViewBag.GuestCapacity = house.GuestCapacity;

            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                await _reservationService.CreateGuestReservationAsync(dto);

                return RedirectToAction(nameof(Success));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(dto);
            }
        }

        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }
    }
}
