using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;

namespace MYAcademy_AirbnbProject.Dtos.ExploreDtos
{
    public class ExploreViewModel
    {
        public List<ResultHouseDto> Houses { get; set; } = new();

        public List<ResultDistrictDto> Districts { get; set; } = new();
        public List<ResultCategoryDto> Categories { get; set; } = new();
        public List<ResultAmenityDto> Amenities { get; set; } = new();

        public Dictionary<string, double> HouseRatings { get; set; } = new();

        public string? DistrictId { get; set; }
        public string? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public int? GuestCount { get; set; }

        public DateTime? CheckInDate { get; set; }
        public DateTime? CheckOutDate { get; set; }

        public double? MinRating { get; set; }

        public List<string> SelectedAmenityIds { get; set; } = new();

        public string SortBy { get; set; } = "newest";

        public int TotalHouseCount { get; set; }
    }
}