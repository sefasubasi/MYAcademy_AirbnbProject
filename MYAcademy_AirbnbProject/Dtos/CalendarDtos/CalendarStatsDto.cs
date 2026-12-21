namespace MYAcademy_AirbnbProject.Dtos.CalendarDtos
{
    public class CalendarStatsDto
    {
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public int TonightStays { get; set; }

        public int OccupiedHouses { get; set; }
        public int TotalHouses { get; set; }
        public double OccupancyRate { get; set; }

        public int MonthlyCheckIns { get; set; }
    }
}