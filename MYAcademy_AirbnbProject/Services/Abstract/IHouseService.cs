using MYAcademy_AirbnbProject.Dtos.HouseDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IHouseService
    {
        Task<List<ResultHouseDto>> GetAllHousesAsync();
        Task<GetByIdHouseDto> GetByIdHousesAsync(string id);
        Task CreateHouseAsync(CreateHouseDto createHouseDto);
        Task UpdateHouseAsycn(UpdateHouseDto updateHouseDto);
        Task DeleteHouseAsync(string id);
    }
}
