namespace MYAcademy_AirbnbProject.Dtos.CalendarDtos
{
    public class CalendarReservationDto
    {
        public string ReservationId { get; set; } = string.Empty;

        public string HouseId { get; set; } = string.Empty;
        public string HouseTitle { get; set; } = string.Empty;

        public string AppUserId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;

        public string CityName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }

        public int GuestCount { get; set; }
        public int AccommodationDays { get; set; }

        public decimal TotalPrice { get; set; }

        public string ReservationStatus { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
    }
}