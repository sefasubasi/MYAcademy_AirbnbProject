
namespace MYAcademy_AirbnbProject.Dtos.AppUserDtos
{
    public class CustomerListDto
    {
        public string AppUserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Country { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }

        public int ReservationCount { get; set; }
        public decimal TotalSpending { get; set; }

        public string LastAccommodation { get; set; }
        public DateTime? LastReservationDate { get; set; }

        public string CustomerSegment { get; set; }
    }
}
