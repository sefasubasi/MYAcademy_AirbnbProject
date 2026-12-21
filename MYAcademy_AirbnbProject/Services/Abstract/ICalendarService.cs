using MYAcademy_AirbnbProject.Dtos.CalendarDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface ICalendarService
    {
        Task<CalendarDataDto> GetCalendarDataAsync(
            DateTime startDate,
            DateTime endDate);

        Task<CalendarStatsDto> GetCalendarStatsAsync(
    DateTime selectedMonth,
    DateTime? referenceDate = null);
    }
}