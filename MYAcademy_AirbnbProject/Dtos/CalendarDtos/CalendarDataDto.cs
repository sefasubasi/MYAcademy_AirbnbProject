namespace MYAcademy_AirbnbProject.Dtos.CalendarDtos
{
    public class CalendarDataDto
    {
        public CalendarStatsDto Stats { get; set; } = new();

        public List<CalendarReservationDto> Reservations { get; set; } = new();

        public List<CalendarReservationDto> TodayReservations { get; set; } = new();

        public List<CalendarReservationDto> UpcomingReservations { get; set; } = new();
    }
}