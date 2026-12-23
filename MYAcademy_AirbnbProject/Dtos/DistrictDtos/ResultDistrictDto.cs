namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class ResultDistrictDto
    {
        public string DistrictId { get; set; }
        public string DistrictName { get; set; }
        public string CityId { get; set; }
        public string CityName { get; set; }

        public string Description { get; set; }
        public string ShortDescription { get; set; }
        public string ImageUrl { get; set; }
        public string TransportInfo { get; set; }

        public double DistanceToCenter { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public List<string> Highlights { get; set; } = new();

        public string CardColor { get; set; } = "#C68A2D";

        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }
        public int FeaturedOrder { get; set; }

        public int HouseCount { get; set; }
        public int ReservationCount { get; set; }

        public decimal AverageNightlyPrice { get; set; }
        public decimal Revenue { get; set; }

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
    }
}