
namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ResultReservationDto
    {
        public string ReservationId { get; set; }
        public string HouseId { get; set; }
        public string AppUserId { get; set; }

        public string GuestName { get; set; }
        public string GuestEmail { get; set; }

        public string HouseTitle { get; set; }
        public string DistrictName { get; set; }
        public string CityName { get; set; }

        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public int NightCount { get; set; }
        public int GuestCount { get; set; }

        public decimal PricePerNight { get; set; }
        public decimal TotalPrice { get; set; }

        public string PaymentStatus { get; set; }
        public string PaymentMethod { get; set; }
        public string ReservationStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CancellationStatus { get; set; }
        public string CancellationReason { get; set; }
        public DateTime? CancellationRequestedDate { get; set; }
        public DateTime? CancellationReviewedDate { get; set; }
        public DateTime? CancelledDate { get; set; }
    }
}
