
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationsAsync();
        Task<GetByIdReservationDto> GetByIdReservationAsync(string id);

        Task CreateReservationAsync(CreateReservationDto createReservationDto);
        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);
        Task DeleteReservationAsync(string id);

        Task UpdateReservationStatusAsync(string id, string status);
        Task UpdatePaymentStatusAsync(string id, string paymentStatus);

        Task<ReservationCreateOptionsDto> GetReservationCreateOptionsAsync();

        Task<List<ResultReservationDto>> GetCancelledReservationsAsync();
        Task RestoreCancelledReservationAsync(string id);
        Task PermanentlyDeleteCancelledReservationAsync(string id);
    }
}
