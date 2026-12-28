
using System.ComponentModel.DataAnnotations;

namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class UpdateReviewDto
    {
        [Required]
        public string ReviewId { get; set; }

        [Required]
        public string HouseId { get; set; }

        [Required]
        public string AppUserId { get; set; }

        [Required]
        public string Comment { get; set; }

        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        public int Rating { get; set; }

        public DateTime CreatedDate { get; set; }

        public bool IsActive { get; set; }

        public string Status { get; set; }
    }
}
