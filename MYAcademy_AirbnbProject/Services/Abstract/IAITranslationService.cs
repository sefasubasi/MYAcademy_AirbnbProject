using MYAcademy_AirbnbProject.Dtos.TranslationDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IAITranslationService
    {
        Task<TranslateHouseResponseDto> TranslateHouseAsync(TranslateHouseRequestDto request);
        Task<ReviewAnalysisResponseDto> AnalyzeReviewsAsync(List<ReviewAnalysisItemDto> reviews);
    }
}