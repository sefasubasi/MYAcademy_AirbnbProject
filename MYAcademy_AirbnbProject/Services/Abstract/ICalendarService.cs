using Business.DTOs.Calendar;

namespace Business.Abstract
{
    public interface ICalendarService
    {
        Task<CalendarDataDto> GetCalendarDataAsync(DateTime startDate,DateTime endDate);
        Task<CalendarStatsDto> GetCalendarStatsAsync(DateTime date);
    }
}