using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using CarRentalAgencyManagementSystem.Repositories;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Threading.Tasks;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IRental rentalrepo;

        public RentalsController(ApplicationDbContext context,IRental rental)
        {
            _context = context;
            rentalrepo = rental;
        }

        // GET: Rentals
        public async Task<IActionResult> Index()
        {
            //var rentals = await rentalrepo.GetAllRentals();
            //return View(rentals);
            var applicationDbContext = _context.Rentals.Include(r => r.Car).Include(r => r.Customer);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Rentals/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals
                .Include(r => r.Car)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(m => m.RentalId == id);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
            //if (id == null)
            //{
            //    return NotFound();
            //}
            //var rental = await rentalrepo.GetRentalById(id.Value);
            //if (rental == null)
            //{
            //    return NotFound();
            //}
            //return View(rental);
        }

        // GET: Rentals/Create
        public IActionResult Create()
        {
            ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId");
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            return View();
        }

        // POST: Rentals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CarId,CustomerId,StartDate,EndDate,Status")] Rental rental)
        {
            if (ModelState.IsValid)
            {
                var car = await _context.Cars.FindAsync(rental.CarId);
                if (car == null)
                {
                    ModelState.AddModelError("CarId", "Invalid Car selected.");
                    return View(rental);
                }

                // 🔹 Check for overlapping rentals of the same car
                var overlappingRental = await _context.Rentals
                    .Where(r => r.CarId == rental.CarId
                                && (r.Status == "Booked" || r.Status == "Active")) // only block if currently reserved
                    .Where(r => rental.StartDate < r.EndDate && rental.EndDate > r.StartDate)
                    .FirstOrDefaultAsync();

                if (overlappingRental != null)
                {
                    ModelState.AddModelError("", "This car is already booked in the selected period.");
                    return View(rental);
                }

                // 🔹 Calculate rental cost
                var days = (rental.EndDate - rental.StartDate).Days;
                if (days < 1)
                {
                    days = 1;
                }
                rental.TotalCosts = car.DailyRate * days;

                // 🔹 Set status, but don't blindly block car for future rentals
                rental.Status = "Booked";
                car.IsAvailable = false;

                await rentalrepo.AddRental(rental); // save rental
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(rental);
        }



        // GET: Rentals/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals.FindAsync(id);
            if (rental == null)
            {
                return NotFound();
            }
            ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            return View(rental);
           
        }

        // POST: Rentals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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
                try
                {
                    // 🔹 Recalculate cost before saving
                    var car = await _context.Cars.FindAsync(rental.CarId);
                    if (car == null)
                    {
                        ModelState.AddModelError("CarId", "Invalid Car selected.");
                        ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
                        ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
                        return View(rental);
                    }

                    var days = (rental.EndDate - rental.StartDate).Days;
                    if (days < 1) days = 1;

                    rental.TotalCosts = car.DailyRate * days;

                    _context.Update(rental);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RentalExists(rental.RentalId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index)); // ✅ Don't forget redirect after save
            }

            // if invalid, reload dropdowns and return view
            ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            return View(rental);
        }


        // GET: Rentals/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rental = await _context.Rentals
                .Include(r => r.Car)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(m => m.RentalId == id);
            if (rental == null)
            {
                return NotFound();
            }

            return View(rental);
            //if (id == null)
            //{
            //    return NotFound();
            //}
            //var rental = await rentalrepo.GetRentalById(id.Value);
            //if (rental == null)
            //{
            //    return NotFound();
            //}
            //return View(rental);
        }

        // POST: Rentals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _context.Rentals.FindAsync(id);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
            }
            var car = await _context.Cars.FindAsync(rental.CarId);
            car.IsAvailable = true;
            rental.Status = "Available";

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            //var rental = await rentalrepo.GetRentalById(id);
            //if (rental != null)
            //{
            //    await rentalrepo.DeleteRental(id);
            //}
            //return RedirectToAction(nameof(Index));

        }

        private bool RentalExists(int id)
        {
            return _context.Rentals.Any(e => e.RentalId == id);
            //var rental =  rentalrepo.GetRentalById(id);
            //return (rental != null);

        }

        //public async Task<IActionResult> CalculatedCosts(int id)
        //{
        //    var rental = await rentalrepo.GetRentalById(id);
        //    if (rental == null)
        //    {
        //        return NotFound();
        //    }
        //    var cost = await rentalrepo.CalculateCost(id);
        //    return View(cost);
        //}
    }
}

