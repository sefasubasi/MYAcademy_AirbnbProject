
namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class UpdateDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string CityId { get; set; }
        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string ImageUrl { get; set; }
        public string TransportInfo { get; set; }
        public double DistanceToCenter { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<string> Highlights { get; set; } = new();
        public string CardColor { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public int FeaturedOrder { get; set; }
    }
}
