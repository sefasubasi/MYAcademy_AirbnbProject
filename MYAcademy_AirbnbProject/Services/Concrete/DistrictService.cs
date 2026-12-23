
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DistrictDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<City> _cityCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<Review> _reviewCollection;

        public DistrictService(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var client = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var database = client.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _districtCollection = database.GetCollection<District>(
                mongoDbSettings.Value.DistrictCollectionName);

            _cityCollection = database.GetCollection<City>(
                mongoDbSettings.Value.CityCollectionName);

            _houseCollection = database.GetCollection<House>(
                mongoDbSettings.Value.HouseCollectionName);

            _reservationCollection = database.GetCollection<Reservation>(
                mongoDbSettings.Value.ReservationCollectionName);
            _reviewCollection = database.GetCollection<Review>(
    mongoDbSettings.Value.ReviewCollectionName);
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            return await MapDistrictsAsync(districts);
        }

        public async Task<ResultDistrictDto?> GetByIdDistrictAsync(string id)
        {
            var district = await _districtCollection
                .Find(x => x.DistrictId == id)
                .FirstOrDefaultAsync();

            if (district == null)
                return null;

            var result = await MapDistrictsAsync(new List<District> { district });

            return result.FirstOrDefault();
        }

        public async Task<DistrictDashboardDto> GetDistrictDashboardAsync()
        {
            var districts = await GetAllDistrictsAsync();

            return new DistrictDashboardDto
            {
                TotalDistricts = districts.Count,
                ActiveDistricts = districts.Count(x => x.IsActive),
                FeaturedDistricts = districts.Count(x => x.IsFeatured),
                TotalHouses = districts.Sum(x => x.HouseCount),
                TotalReservations = districts.Sum(x => x.ReservationCount),
                TotalRevenue = districts.Sum(x => x.Revenue),

                AverageNightlyPrice = districts.Sum(
                        x => x.AverageNightlyPrice * x.HouseCount
                    ) / Math.Max(districts.Sum(x => x.HouseCount), 1),

                TopRevenueDistrict = districts
                    .OrderByDescending(x => x.Revenue)
                    .FirstOrDefault()?.DistrictName ?? "-",

                Districts = districts
            };
        }

        public async Task CreateDistrictAsync(CreateDistrictDto dto)
        {
            var district = new District
            {
                DistrictId = ObjectId.GenerateNewId().ToString(),
                DistrictName = dto.DistrictName,
                CityId = dto.CityId,
                Description = dto.Description,
                ShortDescription = dto.ShortDescription,
                ImageUrl = dto.ImageUrl,
                TransportInfo = dto.TransportInfo,
                DistanceToCenter = dto.DistanceToCenter,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Highlights = dto.Highlights ?? new List<string>(),
                CardColor = dto.CardColor,
                IsActive = dto.IsActive,
                IsFeatured = dto.IsFeatured,
                FeaturedOrder = dto.FeaturedOrder
            };

            await _districtCollection.InsertOneAsync(district);
        }

        public async Task UpdateDistrictAsync(UpdateDistrictDto dto)
        {
            var district = new District
            {
                DistrictId = dto.DistrictId,
                DistrictName = dto.DistrictName,
                CityId = dto.CityId,
                Description = dto.Description,
                ShortDescription = dto.ShortDescription,
                ImageUrl = dto.ImageUrl,
                TransportInfo = dto.TransportInfo,
                DistanceToCenter = dto.DistanceToCenter,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Highlights = dto.Highlights ?? new List<string>(),
                CardColor = dto.CardColor,
                IsActive = dto.IsActive,
                IsFeatured = dto.IsFeatured,
                FeaturedOrder = dto.FeaturedOrder
            };

            await _districtCollection.ReplaceOneAsync(
                x => x.DistrictId == dto.DistrictId,
                district);
        }

        public async Task DeleteDistrictAsync(string id)
        {
            var hasHouses = await _houseCollection
                .Find(x => x.DistrictId == id)
                .AnyAsync();

            if (hasHouses)
            {
                throw new InvalidOperationException(
                    "Bu bölgeye bağlı konaklama kayıtları bulunduğu için silinemez.");
            }

            await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
        }

        public async Task ToggleDistrictStatusAsync(string id)
        {
            var district = await _districtCollection
                .Find(x => x.DistrictId == id)
                .FirstOrDefaultAsync();

            if (district == null)
                return;

            district.IsActive = !district.IsActive;

            await _districtCollection.ReplaceOneAsync(
                x => x.DistrictId == id,
                district);
        }

        public async Task ToggleDistrictFeaturedAsync(string id)
        {
            var district = await _districtCollection
                .Find(x => x.DistrictId == id)
                .FirstOrDefaultAsync();

            if (district == null)
                return;

            district.IsFeatured = !district.IsFeatured;

            await _districtCollection.ReplaceOneAsync(
                x => x.DistrictId == id,
                district);
        }

        private async Task<List<ResultDistrictDto>> MapDistrictsAsync(
            List<District> districts)
        {
            var cities = await _cityCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var reviews = await _reviewCollection.Find(x => x.IsActive).ToListAsync();
            var cityDictionary = cities.ToDictionary(
                x => x.CityId,
                x => x.CityName);

            var houseDictionary = houses.ToDictionary(
                x => x.HouseId,
                x => x);



            var result = new List<ResultDistrictDto>();

            foreach (var district in districts)
            {
                var districtHouses = houses
                    .Where(x => x.DistrictId == district.DistrictId
                                && x.IsActive
                                && x.IsPublished)
                    .ToList();

                var houseIds = districtHouses
                    .Select(x => x.HouseId)
                    .ToHashSet();

                var districtReservations = reservations
                    .Where(x => houseIds.Contains(x.HouseId)
                                && x.ReservationStatus != "Cancelled")
                    .ToList();

                var paidReservations = districtReservations
                    .Where(x => x.PaymentStatus == "Paid")
                    .ToList();

                var districtReviews = reviews
    .Where(x => houseIds.Contains(x.HouseId))
    .ToList();

                result.Add(new ResultDistrictDto
                {
                    DistrictId = district.DistrictId,
                    DistrictName = district.DistrictName,
                    CityId = district.CityId,
                    CityName = cityDictionary.TryGetValue(
        district.CityId, out var cityName)
        ? cityName
        : "Bilinmeyen şehir",

                    Description = district.Description,
                    ShortDescription = district.ShortDescription,
                    ImageUrl = district.ImageUrl,
                    TransportInfo = district.TransportInfo,
                    DistanceToCenter = district.DistanceToCenter,
                    Latitude = district.Latitude,
                    Longitude = district.Longitude,
                    Highlights = district.Highlights ?? new List<string>(),
                    CardColor = district.CardColor,
                    IsActive = district.IsActive,
                    IsFeatured = district.IsFeatured,
                    FeaturedOrder = district.FeaturedOrder,

                    HouseCount = districtHouses.Count,
                    ReservationCount = districtReservations.Count,

                    AverageNightlyPrice = districtHouses.Count > 0
        ? districtHouses.Average(x => x.PricePerNight)
        : 0,

                    Revenue = paidReservations.Sum(x => x.TotalPrice),

                    ReviewCount = districtReviews.Count,

                    AverageRating = districtReviews.Count > 0
        ? Math.Round(districtReviews.Average(x => x.Rating), 1)
        : 0
                });
            }

            return result
                .OrderByDescending(x => x.IsFeatured)
                .ThenBy(x => x.FeaturedOrder)
                .ToList();
        }
    }
}
