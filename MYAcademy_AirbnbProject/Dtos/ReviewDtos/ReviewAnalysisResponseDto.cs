
namespace MYAcademy_AirbnbProject.Dtos.ReviewDtos
{
    public class ReviewAnalysisResponseDto
    {
        public string OverallSummary { get; set; }
        public List<string> PositiveTrends { get; set; }
        public List<string> NegativeTrends { get; set; }
        public List<string> CommonComplaints { get; set; }
        public List<string> Recommendations { get; set; }
    }
}
