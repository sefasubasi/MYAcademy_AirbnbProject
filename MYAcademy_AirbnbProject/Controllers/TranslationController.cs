using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.TranslationDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize]
    public class TranslationController : Controller
    {
        private readonly IAITranslationService _translationService;

        public TranslationController(
            IAITranslationService translationService)
        {
            _translationService = translationService;
        }

        [HttpPost]
        public async Task<IActionResult> TranslateHouse(
            [FromBody] TranslateHouseRequestDto request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Title) ||
                string.IsNullOrWhiteSpace(request.Description))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Başlık ve açıklama alanları zorunludur."
                });
            }

            try
            {
                var result = await _translationService.TranslateHouseAsync(request);

                return Ok(new
                {
                    success = true,
                    data = result
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Çeviri işlemi sırasında bir hata oluştu."
                });
            }
        }
    }
}