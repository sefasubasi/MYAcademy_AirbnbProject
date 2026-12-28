
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MYAcademy_AirbnbProject.Dtos.DashboardDtos;
using MYAcademy_AirbnbProject.Entities;
using MYAcademy_AirbnbProject.Services.Abstract;
using MYAcademy_AirbnbProject.Settings;

namespace MYAcademy_AirbnbProject.Services.Concrete
{
    public class DashboardService : IDashboardService
    {
        private readonly IMongoCollection<Reservation> _reservationCollection;
        private readonly IMongoCollection<AppUser> _appUserCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly IMongoCollection<Review> _reviewCollection;

        public DashboardService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);

            _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
            _appUserCollection = database.GetCollection<AppUser>(settings.Value.AppUserCollectionName);
            _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
            _reviewCollection = database.GetCollection<Review>(settings.Value.ReviewCollectionName);
        }

        public async Task<ResultDashboardDto> GetDashboardDataAsync()
        {
            var reservations = await _reservationCollection.Find(x => true).ToListAsync();
            var validReservations = reservations.Where(x =>!string.Equals(x.ReservationStatus, "Cancelled",StringComparison.OrdinalIgnoreCase) &&!string.Equals(x.ReservationStatus, "İptal Edildi",StringComparison.OrdinalIgnoreCase)).ToList();
            var users = await _appUserCollection.Find(x => true).ToListAsync();
            var houses = await _houseCollection.Find(x => true).ToListAsync();
            var reviews = await _reviewCollection.Find(x => x.IsActive).ToListAsync();
            var activeHouses = houses.Where(x => x.IsActive && x.IsPublished).ToList();
            var activeHouseIds = activeHouses.Select(x => x.HouseId).Where(x => !string.IsNullOrWhiteSpace(x)).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var today = DateTime.Today;
            var occupiedHouseIds = validReservations.Where(x =>x.CheckInDate.Date <= today && x.CheckOutDate.Date > today &&!string.IsNullOrWhiteSpace(x.HouseId) &&activeHouseIds.Contains(x.HouseId)).Select(x => x.HouseId).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            var occupancyRate = activeHouseIds.Count == 0? 0: Math.Round((double)occupiedHouseIds / activeHouseIds.Count * 100, 1);

            var result = new ResultDashboardDto
            {
                OccupancyRate = occupancyRate,
                TotalReservations = reservations.Count,
                PendingReservations = reservations.Count(x =>x.ReservationStatus == "Pending"),
                ApprovedReservations = reservations.Count(x =>x.ReservationStatus == "Approved"),
                CompletedReservations = reservations.Count(x =>x.ReservationStatus == "Completed"),
                CancelledReservations = reservations.Count(x =>string.Equals(x.ReservationStatus, "Cancelled",StringComparison.OrdinalIgnoreCase) ||string.Equals(x.ReservationStatus, "İptal Edildi",StringComparison.OrdinalIgnoreCase)),
                TotalCustomers = users.Count,
                ActiveCustomers = users.Count(x =>x.IsActive),
                TotalHouses = houses.Count,
                PublishedHouses = houses.Count(x =>x.IsActive && x.IsPublished),
                TotalRevenue = validReservations.Where(x => x.PaymentStatus == "Paid").Sum(x => x.TotalPrice),
                AverageRating = reviews.Count > 0? Math.Round(reviews.Average(x => x.Rating), 1) : 0,
                TotalReviews = reviews.Count
            };

            var currentDate = DateTime.UtcNow.Date;
            var currentMonth = new DateTime(currentDate.Year,currentDate.Month,1);
            var firstMonth = currentMonth.AddMonths(-5);

            for (int i = 0; i < 6; i++)
            {
                var startDate = firstMonth.AddMonths(i);
                var endDate = startDate.AddMonths(1);
                result.MonthLabels.Add(startDate.ToString("MMM yyyy"));
                var revenue = validReservations.Where(x =>x.PaymentStatus == "Paid" && x.CreatedDate >= startDate && x.CreatedDate < endDate).Sum(x => x.TotalPrice);
                result.MonthlyRevenue.Add(revenue);
            }

            result.ReservationStatusLabels = new List<string>
            {
                "Bekleyen",
                "Onaylanan",
                "Tamamlanan",
                "İptal Edilen"
            };

            result.ReservationStatusCounts = new List<int>
            {
                result.PendingReservations,
                result.ApprovedReservations,
                result.CompletedReservations,
                result.CancelledReservations
            };

            return result;
        }
    }
}
