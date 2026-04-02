using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using CarRentalAgencyManagementSystem.Repositories;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class ReportsController : Controller
    {
        private readonly IRental _rentalRepo;
        private readonly IPayment _paymentRepo;
        private readonly ApplicationDbContext _context; // Keep for complex LINQ groupbys

        public ReportsController(IRental rentalRepo, IPayment paymentRepo, ApplicationDbContext context)
        {
            _rentalRepo = rentalRepo;
            _paymentRepo = paymentRepo;
            _context = context;
        }

        // Rental Summary Report
        public async Task<IActionResult> RentalReport()
        {
            var rentals = await _rentalRepo.GetAllWithIncludesAsync();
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
