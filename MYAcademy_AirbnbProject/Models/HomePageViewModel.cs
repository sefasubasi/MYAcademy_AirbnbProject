using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Models
{
    public class HomePageViewModel
    {
        public List<ResultHouseDto> FeaturedHouses { get; set; } = new();
        public List<ResultDistrictDto> FeaturedDistricts { get; set; } = new();
        public List<ResultReviewWithAppUsersDto> Reviews { get; set; } = new();

        public double AverageRating { get; set; }
        public long PublishedReviewCount { get; set; }
    }
}
