
using MYAcademy_AirbnbProject.Dtos.HouseDtos;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Dtos.CategoryDtos;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Dtos.ExploreDtos
{
    public class HouseDetailViewModel
    {
        public GetByIdHouseDto House { get; set; }

        public ResultDistrictDto? District { get; set; }

        public GetByIdCategoryDto? Category { get; set; }

        public List<ResultAmenityDto> Amenities { get; set; } = new();

        public List<ResultReviewWithAppUsersDto> Reviews { get; set; } = new();

        public List<ResultHouseDto> SimilarHouses { get; set; } = new();

        public double AverageRating { get; set; }

        public int ReviewCount { get; set; }
    }
}
