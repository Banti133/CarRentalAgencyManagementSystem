using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using CarRentalAgencyManagementSystem.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly IRental _rentalRepo;
        private readonly ICar _carRepo;
        private readonly ICustomer _customerRepo;
        private readonly ApplicationDbContext _context; // Keep for complex overlap query temporarily

        public RentalsController(IRental rentalRepo, ICar carRepo, ICustomer customerRepo, ApplicationDbContext context)
        {
            _rentalRepo = rentalRepo;
            _carRepo = carRepo;
            _customerRepo = customerRepo;
            _context = context;
        }

        // GET: Rentals
        public async Task<IActionResult> Index()
        {
            var rentals = await _rentalRepo.GetAllWithIncludesAsync();
            return View(rentals);
        }

        // GET: Rentals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalRepo.GetByIdWithIncludesAsync(id.Value);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // GET: Rentals/Create
        public async Task<IActionResult> Create()
        {
            var cars = await _carRepo.GetAllCars();
            var customers = await _customerRepo.GetAllCustomers();
            ViewData["CarId"] = new SelectList(cars, "CarId", "Make");
            ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "Name");
            return View();
        }

        // POST: Rentals/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CarId,CustomerId,StartDate,EndDate,Status")] Rental rental)
        {
            if (ModelState.IsValid)
            {
                var car = await _carRepo.GetCarById(rental.CarId);
                if (car == null)
                {
                    ModelState.AddModelError("CarId", "Invalid Car selected.");
                    return View(rental);
                }

                // Check for overlapping rentals of the same car
                var overlappingRental = await _context.Rentals
                    .Where(r => r.CarId == rental.CarId
                                && (r.Status == "Booked" || r.Status == "Active"))
                    .Where(r => rental.StartDate < r.EndDate && rental.EndDate > r.StartDate)
                    .FirstOrDefaultAsync();

                if (overlappingRental != null)
                {
                    ModelState.AddModelError("", "This car is already booked in the selected period.");
                    var cars = await _carRepo.GetAllCars();
                    var customers = await _customerRepo.GetAllCustomers();
                    ViewData["CarId"] = new SelectList(cars, "CarId", "Make", rental.CarId);
                    ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "Name", rental.CustomerId);
                    return View(rental);
                }

                // Calculate rental cost
                var days = (rental.EndDate - rental.StartDate).Days;
                if (days < 1)
                {
                    days = 1;
                }
                rental.TotalCosts = car.DailyRate * days;

                // Set status
                rental.Status = "Booked";
                car.IsAvailable = false;

                await _rentalRepo.AddRental(rental);
                await _carRepo.UpdateCar(car.CarId, car);

                return RedirectToAction(nameof(Index));
            }

            var allCars = await _carRepo.GetAllCars();
            var allCustomers = await _customerRepo.GetAllCustomers();
            ViewData["CarId"] = new SelectList(allCars, "CarId", "Make", rental.CarId);
            ViewData["CustomerId"] = new SelectList(allCustomers, "CustomerId", "Name", rental.CustomerId);
            return View(rental);
        }

        // GET: Rentals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalRepo.GetByIdWithIncludesAsync(id.Value);
            if (rental == null)
            {
                return NotFound();
            }
            var cars = await _carRepo.GetAllCars();
            var customers = await _customerRepo.GetAllCustomers();
            ViewData["CarId"] = new SelectList(cars, "CarId", "Make", rental.CarId);
            ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "Name", rental.CustomerId);
            return View(rental);
        }

        // POST: Rentals/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RentalId,CarId,CustomerId,StartDate,EndDate,TotalCosts,Status")] Rental rental)
        {
            if (id != rental.RentalId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Recalculate cost
                var car = await _carRepo.GetCarById(rental.CarId);
                if (car == null)
                {
                    ModelState.AddModelError("CarId", "Invalid Car selected.");
                    var cars = await _carRepo.GetAllCars();
                    var customers = await _customerRepo.GetAllCustomers();
                    ViewData["CarId"] = new SelectList(cars, "CarId", "Make", rental.CarId);
                    ViewData["CustomerId"] = new SelectList(customers, "CustomerId", "Name", rental.CustomerId);
                    return View(rental);
                }

                var days = (rental.EndDate - rental.StartDate).Days;
                if (days < 1) days = 1;

                rental.TotalCosts = car.DailyRate * days;

                await _rentalRepo.UpdateRental(id, rental);
                return RedirectToAction(nameof(Index));
            }

            var allCars2 = await _carRepo.GetAllCars();
            var allCustomers2 = await _customerRepo.GetAllCustomers();
            ViewData["CarId"] = new SelectList(allCars2, "CarId", "Make", rental.CarId);
            ViewData["CustomerId"] = new SelectList(allCustomers2, "CustomerId", "Name", rental.CustomerId);
            return View(rental);
        }

        // GET: Rentals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _rentalRepo.GetByIdWithIncludesAsync(id.Value);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
        }

        // POST: Rentals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _rentalRepo.GetRentalById(id);
            if (rental != null)
            {
                var car = await _carRepo.GetCarById(rental.CarId);
                if (car != null)
                {
                    car.IsAvailable = true;
                    await _carRepo.UpdateCar(rental.CarId, car);
                }
                await _rentalRepo.DeleteRental(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool RentalExists(int id)
        {
            // Simplified for repo
            return true;
        }
    }
}
