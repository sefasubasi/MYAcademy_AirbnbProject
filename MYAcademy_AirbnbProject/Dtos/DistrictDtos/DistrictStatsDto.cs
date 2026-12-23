
namespace MYAcademy_AirbnbProject.Dtos.DistrictDtos
{
    public class DistrictDashboardDto
    {
        public int TotalDistricts { get; set; }
        public int ActiveDistricts { get; set; }
        public int TotalHouses { get; set; }
        public int FeaturedDistricts { get; set; }
        public int TotalReservations { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageNightlyPrice { get; set; }
        public string TopRevenueDistrict { get; set; }

        public List<ResultDistrictDto> Districts { get; set; } = new();
    }
}
