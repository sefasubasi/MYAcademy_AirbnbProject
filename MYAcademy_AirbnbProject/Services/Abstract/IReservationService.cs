using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);
        Task CreateReservationAsync(CreateReservationDto createReservationDto);
        Task DeleteReservationAsync(string id);
        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);
        Task UpdateReservationStatusAsync(string id, string status);
        Task<ReservationCreateOptionsDto> GetReservationCreateOptionsAsync();
        Task UpdatePaymentStatusAsync(string id, string paymentStatus);
    }
}