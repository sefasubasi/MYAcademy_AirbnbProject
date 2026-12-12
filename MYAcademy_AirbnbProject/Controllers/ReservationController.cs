using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _reservationService;

        public ReservationController(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public async Task<IActionResult> ReservationList()
        {
            var values = await _reservationService.GetAllReservationsAsync();
            return View(values);
        }

        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            await _reservationService.CreateReservationAsync(createReservationDto);

            return RedirectToAction("ReservationList");
        }
        [HttpGet("/api/reservations")]
        public async Task<IActionResult> GetReservations()
        {
            var values = await _reservationService.GetAllReservationsAsync();
            return Ok(values);
        }


        [HttpPost("/api/reservations")]
        public async Task<IActionResult> CreateReservationApi(
            [FromBody] CreateReservationDto createReservationDto)
        {
            try
            {
                await _reservationService.CreateReservationAsync(createReservationDto);

                return Ok(new
                {
                    Success = true,
                    Message = "Rezervasyon başarıyla oluşturuldu."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }
    }
}