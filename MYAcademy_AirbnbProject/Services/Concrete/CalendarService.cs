
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.CalendarDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class CalendarService : ICalendarService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<City> _cityCollection;

        public CalendarService(IOptions<MongoDbSettings> mongoDbSettings)
        {
            var mongoClient = new MongoClient(mongoDbSettings.Value.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.Value.DatabaseName);

            _reservationCollection = mongoDatabase.GetCollection<Reservation>(mongoDbSettings.Value.ReservationCollectionName);
            _houseCollection = mongoDatabase.GetCollection<House>(mongoDbSettings.Value.HouseCollectionName);
            _appUserCollection = mongoDatabase.GetCollection<AppUser>(mongoDbSettings.Value.AppUserCollectionName);
            _districtCollection = mongoDatabase.GetCollection<District>(mongoDbSettings.Value.DistrictCollectionName);
            _cityCollection = mongoDatabase.GetCollection<City>(mongoDbSettings.Value.CityCollectionName);
        }

        public async Task<List<CalendarReservationDto>> GetCalendarReservationsAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            var cities = await _cityCollection.Find(x => true).ToListAsync();

            var result = new List<CalendarReservationDto>();

            foreach (var reservation in reservations)
            {
                var user = users.FirstOrDefault(x => string.Equals(x.AppUserId?.Trim(), reservation.AppUserId?.Trim(), StringComparison.OrdinalIgnoreCase));
                var house = houses.FirstOrDefault(x => string.Equals(x.HouseId?.Trim(), reservation.HouseId?.Trim(), StringComparison.OrdinalIgnoreCase));
                var district = districts.FirstOrDefault(x => string.Equals(x.DistrictId?.Trim(), house?.DistrictId?.Trim(), StringComparison.OrdinalIgnoreCase));
                var city = cities.FirstOrDefault(x => string.Equals(x.CityId?.Trim(), house?.CityId?.Trim(), StringComparison.OrdinalIgnoreCase));

                result.Add(new CalendarReservationDto
                {
                    ReservationId = reservation.ReservationId,
                    HouseId = reservation.HouseId,
                    HouseTitle = house?.Title ?? "Konaklama bulunamadı",
                    AppUserId = reservation.AppUserId,
                    GuestName = user != null ? $"{user.FirstName} {user.LastName}".Trim() : "Misafir bulunamadı",
                    GuestEmail = user?.Email ?? "-",
                    DistrictName = district?.DistrictName ?? "-",
                    CityName = city?.CityName ?? "-",
                    CheckInDate = reservation.CheckInDate,
                    CheckOutDate = reservation.CheckOutDate,
                    GuestCount = reservation.GuestCount,
                    NightCount = (reservation.CheckOutDate.Date - reservation.CheckInDate.Date).Days,
                    PricePerNight = reservation.PricePerNight,
                    TotalPrice = reservation.TotalPrice,
                    PaymentStatus = reservation.PaymentStatus,
                    PaymentMethod = reservation.PaymentMethod,
                    ReservationStatus = reservation.ReservationStatus,
                    CreatedDate = reservation.CreatedDate
                });
            }

            return result.OrderBy(x => x.CheckInDate).ToList();
        }
    }
}
