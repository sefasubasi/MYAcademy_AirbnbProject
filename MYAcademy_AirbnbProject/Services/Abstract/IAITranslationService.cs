using MYAcademy_AirbnbProject.Dtos.TranslationDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAITranslationService
    {
        Task<TranslateHouseResponseDto> TranslateHouseAsync(TranslateHouseRequestDto request);
    }
}