using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.ReviewDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly IMongoCollection<Review> _ReviewCollection;
        private readonly IMapper _mapper;
        public ReviewService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _ReviewCollection = mongoDatabase.GetCollection<Review>(mongoDbSettings.Value.ReviewCollectionName);

            _mapper = mapper;
        }
        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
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
            return Math.Round(values.Average(x => x.Rating), 1);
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

        public async Task<long> GetTotalReviewCountAsync()
        {
           return await _ReviewCollection.CountDocumentsAsync(x => true);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value =_mapper.Map<Review>(updateReviewDto);
            await _ReviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
        }
    }
}
