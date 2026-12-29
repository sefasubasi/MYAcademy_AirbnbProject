using MYAcademy_AirbnbProject.Entities;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAdminService
    {
        Task<Admin?> LoginAsync(string email, string password);
    }
}