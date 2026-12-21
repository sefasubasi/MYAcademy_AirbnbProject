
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


        [HttpGet]
        public async Task<IActionResult> ReservationList()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();

            ViewBag.CreateOptions =await _reservationService.GetReservationCreateOptionsAsync();

            return View(reservations);
        }


        [HttpGet]
        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(
            CreateReservationDto createReservationDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Lütfen rezervasyon bilgilerini kontrol edin.";
                return RedirectToAction(nameof(ReservationList));
            }

            try
            {
                await _reservationService.CreateReservationAsync(createReservationDto);

                TempData["SuccessMessage"] =
                    "Rezervasyon başarıyla oluşturuldu.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservationStatus(
            string id,
            string status)
        {
            try
            {
                await _reservationService.UpdateReservationStatusAsync(id, status);

                TempData["SuccessMessage"] =
                    "Rezervasyon durumu başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePaymentStatus(
            string id,
            string paymentStatus)
        {
            try
            {
                await _reservationService.UpdatePaymentStatusAsync(
                    id,
                    paymentStatus
                );

                TempData["SuccessMessage"] =
                    "Ödeme durumu başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }
    }
}
