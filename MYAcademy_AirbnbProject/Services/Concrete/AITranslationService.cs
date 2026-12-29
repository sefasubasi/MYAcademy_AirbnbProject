
using System.Text;
using System.Text.Json;
using MYAcademy_AirbnbProject.Dtos.TranslationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AITranslationService : IAITranslationService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public AITranslationService(HttpClient httpClient,IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<TranslateHouseResponseDto> TranslateHouseAsync(TranslateHouseRequestDto request)
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            var model = _configuration["Gemini:Model"] ?? "gemini-2.5-flash";

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Gemini API anahtarı yapılandırılmamış.");

            if (request == null || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description))
                throw new ArgumentException("Başlık ve açıklama alanları boş olamaz.");

            var prompt = $"""
                Translate this accommodation listing from Turkish
                into English and German.

                Preserve the original meaning and details.
                Do not invent information.

                Return only a JSON object with these properties:
                TitleEn, DescriptionEn, TitleDe, DescriptionDe.

                Turkish title: {request.Title}
                Turkish description: {request.Description}
                """;

            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            TitleEn = new { type = "STRING" },
                            DescriptionEn = new { type = "STRING" },
                            TitleDe = new { type = "STRING" },
                            DescriptionDe = new { type = "STRING" }
                        },
                        required = new[]
                        {
                            "TitleEn",
                            "DescriptionEn",
                            "TitleDe",
                            "DescriptionDe"
                        }
                    }
                }
            };

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.Add("x-goog-api-key", apiKey);
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(requestBody),Encoding.UTF8,"application/json");
            using var response = await _httpClient.SendAsync(httpRequest);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException( $"Gemini API Hatası: {(int)response.StatusCode} - {responseContent}");

            using var jsonDocument =
                JsonDocument.Parse(responseContent);

            var translationJson = jsonDocument.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            if (string.IsNullOrWhiteSpace(translationJson))
                throw new InvalidOperationException("Gemini çeviri metni döndürmedi.");

            var result =
                JsonSerializer.Deserialize<TranslateHouseResponseDto>(translationJson,new JsonSerializerOptions{ PropertyNameCaseInsensitive = true});

            if (result == null ||string.IsNullOrWhiteSpace(result.TitleEn) ||string.IsNullOrWhiteSpace(result.DescriptionEn) ||string.IsNullOrWhiteSpace(result.TitleDe) ||string.IsNullOrWhiteSpace(result.DescriptionDe))
                throw new InvalidOperationException("Gemini çeviri sonucu eksik veya geçersiz.");

            return result;
        }


        public async Task<ReviewAnalysisResponseDto> AnalyzeReviewsAsync(List<ReviewAnalysisItemDto> reviews)
        {
            var apiKey = _configuration["Gemini:ApiKey"];
            var model = _configuration["Gemini:Model"]?? "gemini-2.5-flash";

            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException( "Gemini API anahtarı yapılandırılmamış.");

            if (reviews == null || !reviews.Any())
                throw new ArgumentException( "Analiz edilecek yorum bulunamadı.");

            var reviewText = string.Join("\n", reviews.Select((x, i) =>$"{i + 1}. Rating: {x.Rating}/5 - Comment: {x.Comment}"));

            var prompt = $"""
                Analyze the following accommodation customer reviews.

                Identify:
                1. Overall customer feedback summary.
                2. Frequently mentioned positive experiences.
                3. Frequently mentioned negative experiences.
                4. Repeated customer complaints.
                5. Actionable recommendations for management.

                Analyze only the information in the reviews.
                Do not invent facts or make unsupported assumptions.
                Write the analysis in Turkish.

                Reviews: {reviewText}
                """;

            var requestBody = new
            {
                contents = new[]
                {
            new
            {
                parts = new[]
                {
                    new { text = prompt }
                }
            }
        },
                generationConfig = new
                {
                    responseMimeType = "application/json",
                    responseSchema = new
                    {
                        type = "OBJECT",
                        properties = new
                        {
                            OverallSummary = new { type = "STRING" },
                            PositiveTrends = new
                            {
                                type = "ARRAY",
                                items = new { type = "STRING" }
                            },
                            NegativeTrends = new
                            {
                                type = "ARRAY",
                                items = new { type = "STRING" }
                            },
                            CommonComplaints = new
                            {
                                type = "ARRAY",
                                items = new { type = "STRING" }
                            },
                            Recommendations = new
                            {
                                type = "ARRAY",
                                items = new { type = "STRING" }
                            }
                        },
                        required = new[]
                        {
                    "OverallSummary",
                    "PositiveTrends",
                    "NegativeTrends",
                    "CommonComplaints",
                    "Recommendations"
                }
                    }
                }
            };

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
            using var httpRequest = new HttpRequestMessage( HttpMethod.Post, url);

            httpRequest.Headers.Add("x-goog-api-key", apiKey);
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(requestBody),Encoding.UTF8,"application/json");

            using var response =await _httpClient.SendAsync(httpRequest);
            var responseContent =await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API Hatası: {(int)response.StatusCode} - {responseContent}");

            using var jsonDocument = JsonDocument.Parse(responseContent);

            var analysisJson = jsonDocument.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString();

            if (string.IsNullOrWhiteSpace(analysisJson))
                throw new InvalidOperationException("Gemini analiz sonucu döndürmedi.");

            var result =JsonSerializer.Deserialize<ReviewAnalysisResponseDto>(analysisJson,new JsonSerializerOptions{PropertyNameCaseInsensitive = true});

            if (result == null ||string.IsNullOrWhiteSpace(result.OverallSummary))
                throw new InvalidOperationException("Gemini analiz sonucu geçersiz.");

            return result;
        }

    }
}
