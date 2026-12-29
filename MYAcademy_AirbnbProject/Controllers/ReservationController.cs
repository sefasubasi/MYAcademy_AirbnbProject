
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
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
            ViewBag.CreateOptions = await _reservationService.GetReservationCreateOptionsAsync();

            return View(reservations);
        }

        [HttpGet]
        public IActionResult CreateReservation()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Where(x => x.Value?.Errors.Count > 0).SelectMany(x => x.Value!.Errors.Select(e => $"{x.Key}: {e.ErrorMessage}")).ToList();
                TempData["ErrorMessage"] = string.Join(" | ", errors);

                return RedirectToAction(nameof(ReservationList));
            }

            try
            {
                await _reservationService.CreateReservationAsync(createReservationDto);

                TempData["SuccessMessage"] = "Rezervasyon başarıyla oluşturuldu.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservationStatus(string id, string status)
        {
            try
            {
                await _reservationService.UpdateReservationStatusAsync(id, status);
                TempData["SuccessMessage"] = "Rezervasyon durumu başarıyla güncellendi.";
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
            string id, string paymentStatus)
        {
            try
            {
                await _reservationService.UpdatePaymentStatusAsync(id, paymentStatus);

                TempData["SuccessMessage"] = "Ödeme durumu başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReservationDetails(
            string id, string status, string paymentStatus)
        {
            var validReservationStatuses = new[] { "Pending", "Approved", "Completed", "Cancelled" };
            var validPaymentStatuses = new[] { "Pending", "Paid", "Failed", "Refunded" };

            if (string.IsNullOrWhiteSpace(id) ||
                !validReservationStatuses.Contains(status) ||
                !validPaymentStatuses.Contains(paymentStatus))
            {
                TempData["ErrorMessage"] = "Geçersiz rezervasyon veya ödeme durumu.";
                return RedirectToAction(nameof(ReservationList));
            }

            try
            {
                await _reservationService.UpdateReservationDetailsAsync(id, status, paymentStatus);

                TempData["SuccessMessage"] = status == "Cancelled"
                    ? "Rezervasyon iptal edildi ve ödeme durumu otomatik güncellendi."
                    : "Rezervasyon ve ödeme durumları başarıyla güncellendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(ReservationList));
        }

        [HttpGet]
        public async Task<IActionResult> CancellationRequests()
        {
            var values = await _reservationService.GetCancelledReservationsAsync();

            return View(values);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestoreCancelledReservation(string id)
        {
            try
            {
                await _reservationService.RestoreCancelledReservationAsync(id);
                TempData["SuccessMessage"] = "Rezervasyon yeniden beklemeye alındı.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(CancellationRequests));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PermanentlyDeleteCancelledReservation(string id)
        {
            try
            {
                await _reservationService.PermanentlyDeleteCancelledReservationAsync(id);

                TempData["SuccessMessage"] = "İptal edilmiş rezervasyon kalıcı olarak silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(CancellationRequests));
        }
    }
}
