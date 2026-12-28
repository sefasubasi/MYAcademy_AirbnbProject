namespace MYAcademy_AirbnbProject.Dtos.DashboardDtos
{
    public class ResultDashboardDto
    {
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        public int ApprovedReservations { get; set; }
        public int CompletedReservations { get; set; }
        public int CancelledReservations { get; set; }

        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }

        public int TotalHouses { get; set; }
        public int PublishedHouses { get; set; }

        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public double OccupancyRate { get; set; }

        public List<string> MonthLabels { get; set; } = new();
        public List<decimal> MonthlyRevenue { get; set; } = new();

        public List<string> ReservationStatusLabels { get; set; } = new();
        public List<int> ReservationStatusCounts { get; set; } = new();


    }
}