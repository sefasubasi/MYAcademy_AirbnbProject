using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReservationDtos;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _ReviewCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly IMapper _mapper;
        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _ReviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _categoryCollection = mongoDatabase.GetCollection<Category>(mongoDbSettings.Value.CategoryCollectionName);

            _mapper = mapper;
        }
        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);

            value.ReviewId = null;
            value.CreatedDate = DateTime.UtcNow;
            value.IsActive = false;
            value.Status = "Beklemede";

            await _ReviewCollection.InsertOneAsync(value);
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _ReviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewsAsync()
        {
            var values = await _ReviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<double> GetAverageRatingAsync()
        {
            var values = await _ReviewCollection.Find(x => x.IsActive == true && x.Status == "Onaylandı").ToListAsync();
            var ratings = values.ToList();

            if (!ratings.Any())
                return 0;

            return Math.Round(ratings.Average(x => x.Rating), 1);
        }

        public async Task<GetByIdReviewDto> GetByIdReviewAsync(string id)
        {
            var value = await _ReviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdReviewDto>(value);
        }

        public async Task<long> GetLast30DaysReviewCountAsync()
        {
            var last30Days=DateTime.UtcNow.AddDays(-30);
            return await _ReviewCollection.CountDocumentsAsync(x => x.CreatedDate >= last30Days);
        }

        public async Task<long> GetPublishedReviewCountAsync()
        {
            return await _ReviewCollection.CountDocumentsAsync(x => x.IsActive == true && x.Status == "Onaylandı");
        }


        public async Task<List<ResultReviewWithAppUsersDto>> GetAllReviewsWithAppUsersAsync()
        {
            var reviews = await _ReviewCollection.Find(x => true).ToListAsync();
            var userIds = reviews.Select(x => x.AppUserId).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var houseIds = reviews.Select(x => x.HouseId).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            var users = await _appUserCollection.Find(x => userIds.Contains(x.AppUserId)).ToListAsync();
            var houses = await _houseCollection.Find(x => houseIds.Contains(x.HouseId)).ToListAsync();
            var userDictionary = users.ToDictionary(x => x.AppUserId);
            var houseDictionary = houses.ToDictionary(x => x.HouseId);

            var values = _mapper.Map<List<ResultReviewWithAppUsersDto>>(reviews);

            foreach (var item in values)
            {
                if (!string.IsNullOrEmpty(item.AppUserId) && userDictionary.TryGetValue(item.AppUserId, out var user))
                {
                    item.FirstName = user.FirstName;
                    item.LastName = user.LastName;
                }
                else
                {
                    item.FirstName = "Bilinmeyen";
                    item.LastName = "Müşteri";
                }

                if (!string.IsNullOrEmpty(item.HouseId) && houseDictionary.TryGetValue(item.HouseId, out var house))
                {
                    item.HouseName = house.Title;
                }
                else
                {
                    item.HouseName = "Silinmiş konaklama";
                }
            }

            return values;
        }

        public async Task<long> GetTotalReviewCountAsync()
        {
           return await _ReviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var update = Builders<Review>.Update.Set(x => x.Comment, updateReviewDto.Comment).Set(x => x.Rating, updateReviewDto.Rating).Set(x => x.Status, updateReviewDto.Status).Set(x => x.IsActive, updateReviewDto.IsActive);
            await _ReviewCollection.UpdateOneAsync(x => x.ReviewId == updateReviewDto.ReviewId,update);
        }


        public async Task<ReservationCreateOptionsDto> GetReservationCreateOptionsAsync()
        {
            var houses = await _houseCollection.Find(x => x.IsActive && x.IsPublished).ToListAsync();
            var users = await _appUserCollection.Find(x => x.IsActive).ToListAsync();

            return new ReservationCreateOptionsDto
            {
                Houses = houses.Select(x => new ReservationOptionDto{Id = x.HouseId, Name = $"{x.Title} - {x.PricePerNight:N0} ₺ / gece"}).ToList(),
                Users = users.Select(x => new ReservationOptionDto{Id = x.AppUserId, Name = $"{x.FirstName} {x.LastName} - {x.Email}"}).ToList()
            };
        }

        public async Task<Dictionary<int, long>> GetRatingDistributionAsync()
        {
            var reviews = await _ReviewCollection.Find(x => x.IsActive && x.Status == "Onaylandı").ToListAsync();
            return Enumerable.Range(1, 5).ToDictionary(rating => rating, rating => (long)reviews.Count(x => x.Rating == rating));
        }

        public async Task<double> GetPositiveReviewRateAsync()
        {
            var reviews = await _ReviewCollection.Find(x => x.IsActive && x.Status == "Onaylandı").ToListAsync();
            if (!reviews.Any())
                return 0;

            var positiveReviews = reviews.Count(x => x.Rating >= 4);

            return Math.Round((double)positiveReviews / reviews.Count * 100,1);
        }

        public async Task<long> GetPendingReviewCountAsync()
        {
            return await _ReviewCollection.CountDocumentsAsync(x => x.Status == "Beklemede" || x.Status == "Onay Bekliyor" || x.Status == "Pending");
        }
        public async Task<long> GetHiddenReviewCountAsync()
        {
            return await _ReviewCollection.CountDocumentsAsync(x => x.Status == "Gizlendi" || x.Status == "Reddedildi" || x.Status == "Rejected");
        }

        public async Task<Dictionary<string, double>> GetCategoryRatingsAsync()
        {
            var reviews = await _ReviewCollection.Find(x => x.IsActive && x.Status == "Onaylandı").ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var categories = await _categoryCollection.Find(x => true).ToListAsync();
            var result = new Dictionary<string, double>();

            foreach (var category in categories)
            {
                var categoryHouseIds = houses.Where(x => x.CategoryId == category.CategoryId).Select(x => x.HouseId).ToHashSet();
                var categoryReviews = reviews.Where(x => categoryHouseIds.Contains(x.HouseId)).ToList();

                if (categoryReviews.Any()) 
                    result[category.CategoryName] = Math.Round(categoryReviews.Average(x => x.Rating), 1);
            }

            return result;
        }

        public async Task<List<(string HouseName, double AverageRating, long ReviewCount)>>GetTopRatedHousesAsync()
        {
            var reviews = await _ReviewCollection.Find(x => x.IsActive && x.Status == "Onaylandı").ToListAsync();
            var houses = await _houseCollection.Find(x => x.IsActive && x.IsPublished).ToListAsync();

            var result = reviews.GroupBy(x => x.HouseId).Select(group =>
                {
                    var house = houses.FirstOrDefault(x => x.HouseId == group.Key);
                    return new {HouseName = house?.Title ?? "Bilinmeyen Konaklama", AverageRating = Math.Round(group.Average(x => x.Rating), 1), ReviewCount = (long)group.Count()};
                }).Where(x => x.ReviewCount > 0).OrderByDescending(x => x.AverageRating).ThenByDescending(x => x.ReviewCount).Take(5).Select(x => (x.HouseName, x.AverageRating, x.ReviewCount)).ToList();
            
            return result;
        }

        public async Task UpdateReviewStatusAsync(string id,string status,bool isActive)
        {
            var update = Builders<Review>.Update.Set(x => x.Status, status).Set(x => x.IsActive, isActive);

            await _ReviewCollection.UpdateOneAsync(x => x.ReviewId == id, update);
        }

        public async Task<List<ReviewAnalysisItemDto>> GetReviewsForAIAnalysisAsync()
        {
            var reviews = await _ReviewCollection.Find(x => x.IsActive && x.Status == "Onaylandı" &&!string.IsNullOrWhiteSpace(x.Comment)).ToListAsync();

            return reviews.Select(x => new ReviewAnalysisItemDto{Rating = x.Rating,Comment = x.Comment}).ToList();
        }

    }
}
