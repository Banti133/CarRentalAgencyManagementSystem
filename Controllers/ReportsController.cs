using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalAgencyManagementSystem.Data;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Rental Summary Report
        public async Task<IActionResult> RentalReport()
        {
            var rentals = await _context.Rentals
                .Include(r => r.Car)
                .Include(r => r.Customer)
                .ToListAsync();

            return View(rentals);
        }

        // Revenue Analytics
        public async Task<IActionResult> RevenueReport()
        {
            var revenueData = await _context.Payments
                .GroupBy(p => p.PaymentDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalRevenue = g.Sum(p => p.Amount)
                })
                .ToListAsync();

            return View(revenueData);
        }

        // Customer Insights (Top Customers)
        public async Task<IActionResult> CustomerInsights()
        {
            var topCustomers = await _context.Rentals
                .GroupBy(r => r.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    RentalsCount = g.Count(),
                    TotalSpent = g.Sum(r => r.TotalCosts)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(5)
                .ToListAsync();

            return View(topCustomers);
        }
    }
}
