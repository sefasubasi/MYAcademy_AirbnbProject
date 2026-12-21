
namespace MYAcademy_AirbnbProject.Dtos.ReservationDtos
{
    public class ReservationCreateOptionsDto
    {
        public List<ReservationOptionDto> Houses { get; set; } = new();
        public List<ReservationOptionDto> Users { get; set; } = new();
    }

    public class ReservationOptionDto
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal PricePerNight { get; set; }
    }
}
