
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<ResultDistrictDto?> GetByIdDistrictAsync(string id); Task<DistrictDashboardDto> GetDistrictDashboardAsync();
        Task CreateDistrictAsync(CreateDistrictDto dto);
        Task UpdateDistrictAsync(UpdateDistrictDto dto);
        Task DeleteDistrictAsync(string id);

        Task ToggleDistrictStatusAsync(string id);
        Task ToggleDistrictFeaturedAsync(string id);
    }
}
