namespace CarRentalAgencyManagementSystem.Models
{
    public class HomeDashboardViewModel
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveRentals { get; set; }
        public int PaidPaymentsThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public int ReportsReady { get; set; }
        public List<DashboardRentalActivityViewModel> UpcomingRentals { get; set; } = new();
    }

    public class DashboardRentalActivityViewModel
    {
        public string TimeLabel { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
