
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class CreateGuestReservationDto
    {
        [Required]
        public string HouseId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ülke bilgisi zorunludur.")]
        public string Country { get; set; } = "Türkiye";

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
