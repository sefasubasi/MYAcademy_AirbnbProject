using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Abstract
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewsAsync();
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<GetByIdReviewDto> GetByIdReviewAsync(string id);
        Task<double> GetAverageRatingAsync();
        Task<long> GetPublishedReviewCountAsync();
        Task<long> GetTotalReviewCountAsync();
        Task<long> GetLast30DaysReviewCountAsync();
        Task<long> GetPendingReviewCountAsync();
        Task<long> GetHiddenReviewCountAsync();

        Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync();
        Task<Dictionary<int, long>> GetRatingDistributionAsync();
        Task<double> GetPositiveReviewRateAsync();
        Task UpdateReviewStatusAsync(string id, string status, bool isActive);
        Task<Dictionary<string, double>> GetCategoryRatingsAsync();

        Task<List<(string HouseName, double AverageRating, long ReviewCount)>> GetTopRatedHousesAsync();

        Task<List<ReviewAnalysisItemDto>> GetReviewsForAIAnalysisAsync();
    }
}
