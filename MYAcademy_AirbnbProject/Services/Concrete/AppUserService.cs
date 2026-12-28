
using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.AppUserDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class AppUserService : IAppUserService
    {
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMapper _mapper;

        public AppUserService(
            IOptions<MongoDbSettings> mongoDbSettings,
            IMapper mapper)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(
                mongoDbSettings.Value.DatabaseName);

            _appUserCollection = mongoDatabase.GetCollection<AppUser>(
                mongoDbSettings.Value.AppUserCollectionName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(
                mongoDbSettings.Value.ReservationCollectionName);

            _houseCollection = mongoDatabase.GetCollection<House>(
                mongoDbSettings.Value.HouseCollectionName);

            _mapper = mapper;
        }

        public async Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            var values = _mapper.Map<AppUser>(createAppUserDto);
            await _appUserCollection.InsertOneAsync(values);
        }

        public async Task<List<CustomerListDto>> GetAllCustomersAsync()
        {
            var users = await _appUserCollection
                .Find(_ => true)
                .ToListAsync();

            var reservations = await _reservationCollection
                .Find(_ => true)
                .ToListAsync();

            var houses = await _houseCollection
                .Find(_ => true)
                .ToListAsync();

            var now = DateTime.UtcNow;

            var customerList = users.Select(user =>
            {
                var userReservations = reservations
                    .Where(x => x.AppUserId == user.AppUserId)
                    .Where(x =>
                        x.CancelledDate == null &&
                        !string.Equals(
                            x.ReservationStatus,
                            "Cancelled",
                            StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(
                            x.ReservationStatus,
                            "Canceled",
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                var completedReservations = userReservations
                .Where(x => x.CheckOutDate <= now)
                .OrderByDescending(x => x.CheckOutDate)
                .ToList();

                var lastReservation = completedReservations.FirstOrDefault();

                if (lastReservation == null)
                {
                    // Tamamlanmış konaklama yoksa devam eden veya yaklaşan rezervasyonu bul.
                    lastReservation = userReservations
                        .Where(x => x.CheckOutDate > now)
                        .OrderBy(x => x.CheckInDate)
                        .FirstOrDefault();
                }

                var lastHouse = lastReservation == null
                    ? null
                    : houses.FirstOrDefault(
                        x => x.HouseId == lastReservation.HouseId);

                var totalSpending = userReservations
                    .Where(x => string.Equals(
                        x.PaymentStatus,
                        "Paid",
                        StringComparison.OrdinalIgnoreCase))
                    .Sum(x => x.TotalPrice);

                var reservationCount = userReservations.Count;

                var customerSegment =
                    totalSpending >= 50000 || reservationCount >= 5
                        ? "VIP"
                        : "Standart";

                return new CustomerListDto
                {
                    AppUserId = user.AppUserId,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Country = user.Country,
                    CreatedDate = user.CreatedDate,
                    IsActive = user.IsActive,

                    ReservationCount = reservationCount,
                    TotalSpending = totalSpending,

                    LastAccommodation = lastHouse?.Title ?? "-",
                    LastReservationDate = lastReservation?.CheckOutDate,

                    CustomerSegment = customerSegment
                };
            }).ToList();

            return customerList;
        }
    }
}
