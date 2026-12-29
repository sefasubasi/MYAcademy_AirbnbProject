using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Services.Abstract;

namespace MYAcademy_AirbnbProject.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;
        private readonly IAITranslationService _aiTranslationService;

        public ReviewController(IReviewService reviewService, IAITranslationService aiTranslationService)
        {
            _reviewService = reviewService;
            _aiTranslationService = aiTranslationService;
        }

        public IActionResult CreateReview()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
        {
            if (!ModelState.IsValid)
                return View(createReviewDto);

            if (createReviewDto.Rating < 1 || createReviewDto.Rating > 5)
            {
                ModelState.AddModelError(nameof(createReviewDto.Rating), "Puan 1 ile 5 arasında olmalıdır.");
                return View(createReviewDto);
            }

            await _reviewService.CreateReviewAsync(createReviewDto);
            TempData["Success"] = "Değerlendirme başarıyla eklendi.";
            return RedirectToAction(nameof(ReviewList));
        }
        public async Task<IActionResult> ReviewList()
        {
            var values = await _reviewService.GetAllReviewsWithAppUsersAsync();

            ViewBag.AverageRating = await _reviewService.GetAverageRatingAsync();
            ViewBag.PublishedReviewCount = await _reviewService.GetPublishedReviewCountAsync();
            ViewBag.TotalReviewCount = await _reviewService.GetTotalReviewCountAsync();
            ViewBag.Last30DaysReviewCount = await _reviewService.GetLast30DaysReviewCountAsync();

            ViewBag.PositiveReviewRate = await _reviewService.GetPositiveReviewRateAsync();
            ViewBag.RatingDistribution = await _reviewService.GetRatingDistributionAsync();

            ViewBag.CategoryRatings = await _reviewService.GetCategoryRatingsAsync();
            ViewBag.TopRatedHouses = await _reviewService.GetTopRatedHousesAsync();

            return View(values);
        }
        public async Task<IActionResult> ReviewList2()
        {
           var values = await _reviewService.GetAllReviewsWithAppUsersAsync();
            return View(values);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishReview(string id)
        {
            await _reviewService.UpdateReviewStatusAsync(id, "Onaylandı", true);
            TempData["Success"] = "Değerlendirme başarıyla yayınlandı.";
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HideReview(string id)
        {
            await _reviewService.UpdateReviewStatusAsync(id, "Gizlendi", false);
            TempData["Success"] = "Değerlendirme gizlendi.";
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteReview(string id)
        {
            await _reviewService.DeleteReviewAsync(id);
            TempData["Success"] = "Değerlendirme silindi.";
            return RedirectToAction(nameof(ReviewList));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateReview(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var value = await _reviewService.GetByIdReviewAsync(id);

            if (value == null)
                return NotFound();

            var updateDto = new UpdateReviewDto
            {
                ReviewId = value.ReviewId,
                HouseId = value.HouseId,
                AppUserId = value.AppUserId,
                Comment = value.Comment,
                Rating = value.Rating,
                CreatedDate = value.CreatedDate,
                IsActive = value.IsActive,
                Status = value.Status
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReview(UpdateReviewDto updateReviewDto)
        {
            var existingReview = await _reviewService.GetByIdReviewAsync(updateReviewDto.ReviewId);
            if (existingReview == null)
                return NotFound();

            updateReviewDto.HouseId = existingReview.HouseId;
            updateReviewDto.AppUserId = existingReview.AppUserId;

            if (updateReviewDto.Rating < 1 || updateReviewDto.Rating > 5)
            {
                ModelState.AddModelError(nameof(updateReviewDto.Rating),"Puan 1 ile 5 arasında olmalıdır.");
            }

            if (updateReviewDto.Status == "Reddedildi")
                updateReviewDto.IsActive = false;

            if (!ModelState.IsValid)
                return View(updateReviewDto);

            await _reviewService.UpdateReviewAsync(updateReviewDto);

            TempData["Success"] = "Değerlendirme başarıyla güncellendi.";

            return RedirectToAction(nameof(ReviewList));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AnalyzeReviews()
        {
            try
            {
                var reviews = await _reviewService.GetReviewsForAIAnalysisAsync();

                if (reviews == null || !reviews.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Analiz edilecek yayınlanmış yorum bulunamadı."
                    });
                }

                var result = await _aiTranslationService.AnalyzeReviewsAsync(reviews);

                return Json(new{success = true,analysis = result});
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "AI analizi sırasında bir hata oluştu. Lütfen daha sonra tekrar deneyin."
                });
            }
        }

    }
}
