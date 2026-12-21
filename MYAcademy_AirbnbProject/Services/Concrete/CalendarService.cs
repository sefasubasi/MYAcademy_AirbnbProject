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
            var mongoClient = new MongoClient(
                mongoDbSettings.Value.ConnectionString);

            var mongoDatabase = mongoClient.GetDatabase(
                mongoDbSettings.Value.DatabaseName);

            _reservationCollection =
                mongoDatabase.GetCollection<Reservation>(
                    mongoDbSettings.Value.ReservationCollectionName);

            _houseCollection =
                mongoDatabase.GetCollection<House>(
                    mongoDbSettings.Value.HouseCollectionName);

            _appUserCollection =
                mongoDatabase.GetCollection<AppUser>(
                    mongoDbSettings.Value.AppUserCollectionName);

            _districtCollection =
                mongoDatabase.GetCollection<District>(
                    mongoDbSettings.Value.DistrictCollectionName);

            _cityCollection =
                mongoDatabase.GetCollection<City>(
                    mongoDbSettings.Value.CityCollectionName);
        }

        public async Task<CalendarDataDto> GetCalendarDataAsync(
            DateTime startDate,
            DateTime endDate)
        {
            startDate = startDate.Date;
            endDate = endDate.Date;

            if (endDate < startDate)
                throw new ArgumentException(
                    "Bitiş tarihi başlangıç tarihinden önce olamaz.");

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            var sevenDaysLater = today.AddDays(7);

            // Seçilen ayın takvim kayıtları. İptal edilenler de gelir;
            // gösterilip gösterilmeyeceğine arayüzdeki anahtar karar verir.
            var calendarReservations = await _reservationCollection.Find(x =>
                x.CheckInDate < endDate.AddDays(1) &&
                x.CheckOutDate > startDate
            ).ToListAsync();

            // Sağ panel her zaman gerçek bugüne göre sorgulanır.
            // Seçili takvim ayından bağımsızdır.
            var todayReservations = await _reservationCollection.Find(x =>
                x.ReservationStatus != "Cancelled" &&
                x.CheckInDate < tomorrow &&
                x.CheckOutDate > today
            ).ToListAsync();

            // Önümüzdeki 7 gün içinde giriş veya çıkışı olan rezervasyonlar.
            var upcomingReservations = await _reservationCollection.Find(x =>
                x.ReservationStatus != "Cancelled" &&
                (
                    (x.CheckInDate >= today && x.CheckInDate < sevenDaysLater.AddDays(1)) ||
                    (x.CheckOutDate >= today && x.CheckOutDate < sevenDaysLater.AddDays(1))
                )
            ).ToListAsync();

            // İlişkili kayıtları tek seferde alıp DTO eşleştirmesinde kullanıyoruz.
            var allReservations = calendarReservations
                .Concat(todayReservations)
                .Concat(upcomingReservations)
                .GroupBy(x => x.ReservationId)
                .Select(x => x.First())
                .ToList();

            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            var districts = await _districtCollection.Find(x => true).ToListAsync();
            var cities = await _cityCollection.Find(x => true).ToListAsync();

            var houseDictionary = houses
                .Where(x => !string.IsNullOrWhiteSpace(x.HouseId))
                .GroupBy(x => x.HouseId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(),
                    StringComparer.OrdinalIgnoreCase);

            var userDictionary = users
                .Where(x => !string.IsNullOrWhiteSpace(x.AppUserId))
                .GroupBy(x => x.AppUserId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(),
                    StringComparer.OrdinalIgnoreCase);

            var districtDictionary = districts
                .Where(x => !string.IsNullOrWhiteSpace(x.DistrictId))
                .GroupBy(x => x.DistrictId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(),
                    StringComparer.OrdinalIgnoreCase);

            var cityDictionary = cities
                .Where(x => !string.IsNullOrWhiteSpace(x.CityId))
                .GroupBy(x => x.CityId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(x => x.Key, x => x.First(),
                    StringComparer.OrdinalIgnoreCase);

            var dtoDictionary = allReservations.ToDictionary(
                x => x.ReservationId,
                x => MapReservation(
                    x,
                    houseDictionary,
                    userDictionary,
                    districtDictionary,
                    cityDictionary));

            var data = new CalendarDataDto
            {
                // İptaller burada korunur; fCancelled anahtarı tarayıcıda filtreler.
                Reservations = calendarReservations
                    .Where(x => dtoDictionary.ContainsKey(x.ReservationId))
                    .Select(x => dtoDictionary[x.ReservationId])
                    .OrderBy(x => x.CheckInDate)
                    .ToList(),

                TodayReservations = todayReservations
                    .Where(x => dtoDictionary.ContainsKey(x.ReservationId))
                    .Select(x => dtoDictionary[x.ReservationId])
                    .OrderBy(x => x.CheckInDate)
                    .ToList(),

                UpcomingReservations = upcomingReservations
                    .Where(x => dtoDictionary.ContainsKey(x.ReservationId))
                    .Select(x => dtoDictionary[x.ReservationId])
                    .OrderBy(x => x.CheckInDate)
                    .ToList(),

                Stats = await GetCalendarStatsAsync(startDate, today)
            };

            return data;
        }

        public async Task<CalendarStatsDto> GetCalendarStatsAsync(
            DateTime selectedMonth,
            DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.Today).Date;

            var monthStart = new DateTime(
                selectedMonth.Year,
                selectedMonth.Month,
                1);

            var monthEnd = monthStart.AddMonths(1);

            // Bugün konaklaması devam eden rezervasyonlar.
            var todayReservations = await _reservationCollection.Find(x =>
                x.ReservationStatus != "Cancelled" &&
                x.CheckInDate < today.AddDays(1) &&
                x.CheckOutDate > today
            ).ToListAsync();

            // Seçilen ayın girişleri.
            var monthlyReservations = await _reservationCollection.Find(x =>
                x.ReservationStatus != "Cancelled" &&
                x.CheckInDate >= monthStart &&
                x.CheckInDate < monthEnd
            ).ToListAsync();

            // Doluluk hesabının paydası: aktif ve yayındaki evler.
            var activeHouses = await _houseCollection.Find(x =>
                x.IsActive && x.IsPublished
            ).ToListAsync();

            var activeHouseIds = activeHouses
                .Select(x => x.HouseId)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var occupiedHouseIds = todayReservations
                .Where(x =>
                    x.CheckInDate.Date <= today &&
                    x.CheckOutDate.Date > today &&
                    !string.IsNullOrWhiteSpace(x.HouseId) &&
                    activeHouseIds.Contains(x.HouseId))
                .Select(x => x.HouseId)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var totalHouses = activeHouseIds.Count;
            var occupiedHouses = occupiedHouseIds.Count;

            var occupancyRate = totalHouses == 0
                ? 0
                : Math.Round(
                    (double)occupiedHouses / totalHouses * 100, 1);

            return new CalendarStatsDto
            {
                TodayCheckIns = todayReservations.Count(x =>
                    x.CheckInDate.Date == today),

                TodayCheckOuts = todayReservations.Count(x =>
                    x.CheckOutDate.Date == today),

                TonightStays = todayReservations.Count(x =>
                    x.CheckInDate.Date <= today &&
                    x.CheckOutDate.Date > today),

                OccupiedHouses = occupiedHouses,
                TotalHouses = totalHouses,
                OccupancyRate = occupancyRate,

                MonthlyCheckIns = monthlyReservations.Count
            };
        }

        private static CalendarReservationDto MapReservation(
            Reservation reservation,
            Dictionary<string, House> houses,
            Dictionary<string, AppUser> users,
            Dictionary<string, District> districts,
            Dictionary<string, City> cities)
        {
            House? house = null;
            AppUser? user = null;

            if (!string.IsNullOrWhiteSpace(reservation.HouseId))
                houses.TryGetValue(reservation.HouseId, out house);

            if (!string.IsNullOrWhiteSpace(reservation.AppUserId))
                users.TryGetValue(reservation.AppUserId, out user);

            var districtName = "-";
            var cityName = "-";
            var houseTitle = "Konaklama bulunamadı";

            if (house != null)
            {
                houseTitle = house.Title ?? "İsimsiz konaklama";

                if (!string.IsNullOrWhiteSpace(house.DistrictId) &&
                    districts.TryGetValue(house.DistrictId, out var district))
                {
                    districtName = district.DistrictName ?? "-";
                }

                if (!string.IsNullOrWhiteSpace(house.CityId) &&
                    cities.TryGetValue(house.CityId, out var city))
                {
                    cityName = city.CityName ?? "-";
                }
            }

            return new CalendarReservationDto
            {
                ReservationId = reservation.ReservationId,
                HouseId = reservation.HouseId,
                HouseTitle = houseTitle,

                AppUserId = reservation.AppUserId,
                CustomerName = user == null
                    ? "Misafir bulunamadı"
                    : $"{user.FirstName} {user.LastName}".Trim(),

                CityName = cityName,
                DistrictName = districtName,

                CheckInDate = reservation.CheckInDate,
                CheckOutDate = reservation.CheckOutDate,

                GuestCount = reservation.GuestCount,
                AccommodationDays = (
                    reservation.CheckOutDate.Date -
                    reservation.CheckInDate.Date).Days,

                TotalPrice = reservation.TotalPrice,
                ReservationStatus = reservation.ReservationStatus,
                PaymentStatus = reservation.PaymentStatus
            };
        }
    }
}
