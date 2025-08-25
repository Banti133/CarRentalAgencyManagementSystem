using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaymentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Payments.Include(p => p.Rental);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payments
                .Include(p => p.Rental)
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payments/Create
        public IActionResult Create()
        {
            ViewData["RentalId"] = new SelectList(_context.Rentals, "RentalId", "RentalId");
            return View();
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Create([Bind("PaymentId,RentalId,Amount,PaymentDate,PaymentMethod,PaymentStatus")] Payment payment)
        {
            if (ModelState.IsValid)
            {
                var rental = await _context.Rentals.FindAsync(payment.RentalId);
                if (rental == null)
                {
                    ModelState.AddModelError("RentalId", "Invalid Rental selected.");
                    ViewData["RentalId"] = new SelectList(_context.Rentals, "RentalId", "RentalId", payment.RentalId);
                    return View(payment);
                }

                // ✅ Check if amount matches rental cost
                if (payment.Amount == rental.TotalCosts)
                {
                    payment.PaymentStatus = "Paid";   // final status
                    rental.Status = "Paid";           // rental also marked as paid
                }
                else if(rental.Status == "Booked")
                {
                    payment.PaymentStatus = "Paid";   // final status
                    
                }
                else
                {
                    payment.PaymentStatus = "Failed";
                    rental.Status = "PaymentFailed";
                }

                // Always set PaymentDate automatically
                payment.PaymentDate = DateTime.Now;

                _context.Add(payment);
                _context.Update(rental);

                await _context.SaveChangesAsync();   // ✅ only one save

                return RedirectToAction(nameof(Index));
            }

            ViewData["RentalId"] = new SelectList(_context.Rentals, "RentalId", "RentalId", payment.RentalId);
            return View(payment);
        }


        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
            {
                return NotFound();
            }
            ViewData["RentalId"] = new SelectList(_context.Rentals, "RentalId", "RentalId", payment.RentalId);
            return View(payment);
        }

        // POST: Payments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PaymentId,RentalId,Amount,PaymentDate,PaymentMethod,PaymentStatus")] Payment payment)
        {
            if (id != payment.PaymentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(payment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PaymentExists(payment.PaymentId))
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
            ViewData["RentalId"] = new SelectList(_context.Rentals, "RentalId", "RentalId", payment.RentalId);
            return View(payment);
        }

        // GET: Payments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _context.Payments
                .Include(p => p.Rental)
                .FirstOrDefaultAsync(m => m.PaymentId == id);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // POST: Payments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PaymentExists(int id)
        {
            return _context.Payments.Any(e => e.PaymentId == id);
        }
    }
}
