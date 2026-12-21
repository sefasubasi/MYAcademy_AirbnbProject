using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    public class CalendarController : Controller
    {
        private readonly ICalendarService _calendarService;

        public CalendarController(ICalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        public IActionResult ReservationCalendar()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarData(
            DateTime? startDate,
            DateTime? endDate)
        {
            try
            {
                var start = startDate ?? new DateTime(
                    DateTime.Today.Year,
                    DateTime.Today.Month,
                    1);

                var end = endDate ?? start.AddMonths(1).AddDays(-1);

                var result = await _calendarService.GetCalendarDataAsync(
                    start,
                    end);

                return Json(new
                {
                    success = true,
                    data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}