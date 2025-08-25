using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using CarRentalAgencyManagementSystem.Repositories;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ApplicationDbContext _context;
        //private readonly IRental rentalrepo;

        public RentalsController(ApplicationDbContext context)
        {
            _context = context;
            //rentalrepo = rental;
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
        public async Task<IActionResult> Create([Bind("RentalId,CarId,CustomerId,StartDate,EndDate,TotalCosts,Status")] Rental rental)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rental);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            return View(rental);
            //if (ModelState.IsValid)
            //{
            //    await rentalrepo.AddRental(rental);
            //    return RedirectToAction(nameof(Index));
            //}
            //ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            //ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            //return View(rental);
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
            //if (id == null)
            //{
            //    return NotFound();
            //}
            //var rental = await rentalrepo.GetRentalById(id.Value);
            //if (rental == null)
            //{
            //    return NotFound();
            //}
            //ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            //ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            //return View(rental);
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
                return RedirectToAction(nameof(Index));
            }
            ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            return View(rental);
            //if (id != rental.RentalId)
            //{
            //    return NotFound();
            //}
            //if (ModelState.IsValid)
            //{
            //    try
            //    {
            //        await rentalrepo.UpdateRental(id, rental);
            //    }
            //    catch (DbUpdateConcurrencyException)
            //    {
            //        if (!RentalExists(rental.RentalId))
            //        {
            //            return NotFound();
            //        }
            //        else
            //        {
            //            throw;
            //        }
            //    }
            //    return RedirectToAction(nameof(Index));
            //}
            //ViewData["CarId"] = new SelectList(_context.Cars, "CarId", "CarId", rental.CarId);
            //ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", rental.CustomerId);
            //return View(rental);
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
