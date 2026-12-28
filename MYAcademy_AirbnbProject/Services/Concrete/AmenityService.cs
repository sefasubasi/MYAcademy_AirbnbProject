using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AmenityDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AmenityService : IAmenityService
    {
        private readonly IMongoCollection<Amenity> _amenityCollection;
        private readonly IMapper _mapper;

        public AmenityService(IOptions<MongoDbSettings> mongoDbSettings, IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _amenityCollection = mongoDatabase.GetCollection<Amenity>(mongoDbSettings.Value.AmenityCollectionName);
            _mapper = mapper;
        }

        public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        public async Task<List<ResultAmenityDto>> GetActiveAmenitiesAsync()
        {
            var values = await _amenityCollection.Find(x => x.IsActive).ToListAsync();
            return _mapper.Map<List<ResultAmenityDto>>(values);
        }

        public async Task<GetByIdAmenityDto> GetByIdAmenityAsync(string id)
        {
            var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();

            return value == null ? null : _mapper.Map<GetByIdAmenityDto>(value);
        }

        public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
        {
            var value = _mapper.Map<Amenity>(createAmenityDto);
            await _amenityCollection.InsertOneAsync(value);
        }

        public async Task UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
        {
            var value = _mapper.Map<Amenity>(updateAmenityDto);
            await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, value);
        }

        public async Task DeleteAmenityAsync(string id)
        {
            var amenity = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();

            if (amenity == null)
                return;

            var update = Builders<Amenity>.Update.Set(x => x.IsActive, !amenity.IsActive);
            await _amenityCollection.UpdateOneAsync(x => x.AmenityId == id, update);
        }
    }
}
