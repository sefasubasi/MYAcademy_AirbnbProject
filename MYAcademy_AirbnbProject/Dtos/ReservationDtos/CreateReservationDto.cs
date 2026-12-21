
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "Konaklama seçilmelidir.")]
        public string HouseId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Misafir seçilmelidir.")]
        public string AppUserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giriş tarihi zorunludur.")]
        public DateTime CheckInDate { get; set; }

        [Required(ErrorMessage = "Çıkış tarihi zorunludur.")]
        public DateTime CheckOutDate { get; set; }

        [Range(1, 100, ErrorMessage = "Misafir sayısı en az 1 olmalıdır.")]
        public int GuestCount { get; set; }

        [Required(ErrorMessage = "Ödeme yöntemi seçilmelidir.")]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
