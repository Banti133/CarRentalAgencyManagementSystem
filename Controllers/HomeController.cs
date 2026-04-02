using System.Diagnostics;
using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            var totalCars = await _context.Cars.CountAsync();
            var availableCars = await _context.Cars.CountAsync(car => car.IsAvailable);
            var totalCustomers = await _context.Customers.CountAsync();
            var activeRentals = await _context.Rentals.CountAsync(rental =>
                rental.Status == "Booked" || rental.Status == "Active" || rental.Status == "Paid");
            var paidPaymentsThisMonth = await _context.Payments.CountAsync(payment =>
                payment.PaymentStatus == "Paid" && payment.PaymentDate >= monthStart);
            var revenueThisMonth = await _context.Payments
                .Where(payment => payment.PaymentStatus == "Paid" && payment.PaymentDate >= monthStart)
                .SumAsync(payment => (decimal?)payment.Amount) ?? 0m;

            var upcomingRentals = await _context.Rentals
                .Include(rental => rental.Car)
                .Include(rental => rental.Customer)
                .OrderBy(rental => rental.StartDate)
                .Take(3)
                .Select(rental => new DashboardRentalActivityViewModel
                {
                    TimeLabel = rental.StartDate.ToString("dd MMM"),
                    Title = $"{(rental.Car != null ? rental.Car.Make + " " + rental.Car.Model : "Vehicle")} pickup",
                    Description = $"{(rental.Customer != null ? rental.Customer.Name : "Customer")} - {rental.Status}"
                })
                .ToListAsync();

            var model = new HomeDashboardViewModel
            {
                TotalCars = totalCars,
                AvailableCars = availableCars,
                TotalCustomers = totalCustomers,
                ActiveRentals = activeRentals,
                PaidPaymentsThisMonth = paidPaymentsThisMonth,
                RevenueThisMonth = revenueThisMonth,
                ReportsReady = 3,
                UpcomingRentals = upcomingRentals
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
