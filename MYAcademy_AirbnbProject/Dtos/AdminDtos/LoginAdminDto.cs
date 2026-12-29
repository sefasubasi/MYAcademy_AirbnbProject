using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.AdminDtos
{
    public class LoginAdminDto
    {
        [Required(ErrorMessage = "E-posta zorunludur.")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}