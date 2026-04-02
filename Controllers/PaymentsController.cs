using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CarRentalAgencyManagementSystem.Models;
using CarRentalAgencyManagementSystem.Repositories;

namespace CarRentalAgencyManagementSystem.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly IPayment _paymentRepo;
        private readonly IRental _rentalRepo;

        public PaymentsController(IPayment paymentRepo, IRental rentalRepo)
        {
            _paymentRepo = paymentRepo;
            _rentalRepo = rentalRepo;
        }

        // GET: Payments
        public async Task<IActionResult> Index()
        {
            var payments = await _paymentRepo.GetAllWithIncludesAsync();
            return View(payments);
        }

        // GET: Payments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _paymentRepo.GetByIdWithIncludesAsync(id.Value);
            if (payment == null)
            {
                return NotFound();
            }

            return View(payment);
        }

        // GET: Payments/Create
        public async Task<IActionResult> Create()
        {
            var rentals = await _rentalRepo.GetAllRentals();
            ViewData["RentalId"] = new SelectList(rentals, "RentalId", "RentalId");
            return View();
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PaymentId,RentalId,Amount,PaymentDate,PaymentMethod,PaymentStatus")] Payment payment)
        {
            if (ModelState.IsValid)
            {
                var rental = await _rentalRepo.GetRentalById(payment.RentalId);
                if (rental == null)
                {
                    ModelState.AddModelError("RentalId", "Invalid Rental selected.");
                    var rentals = await _rentalRepo.GetAllRentals();
                    ViewData["RentalId"] = new SelectList(rentals, "RentalId", "RentalId", payment.RentalId);
                    return View(payment);
                }

                // Check if amount matches rental cost
                if (payment.Amount == rental.TotalCosts)
                {
                    payment.PaymentStatus = "Paid";
                    rental.Status = "Paid";
                }
                else if (rental.Status == "Booked")
                {
                    payment.PaymentStatus = "Paid";
                }
                else
                {
                    payment.PaymentStatus = "Failed";
                    rental.Status = "PaymentFailed";
                }

                payment.PaymentDate = DateTime.Now;

                await _paymentRepo.AddPayment(payment);
                await _rentalRepo.UpdateRental(rental.RentalId, rental);

                return RedirectToAction(nameof(Index));
            }

            var allRentals = await _rentalRepo.GetAllRentals();
            ViewData["RentalId"] = new SelectList(allRentals, "RentalId", "RentalId", payment.RentalId);
            return View(payment);
        }

        // GET: Payments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _paymentRepo.GetByIdWithIncludesAsync(id.Value);
            if (payment == null)
            {
                return NotFound();
            }
            var rentals = await _rentalRepo.GetAllRentals();
            ViewData["RentalId"] = new SelectList(rentals, "RentalId", "RentalId", payment.RentalId);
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
                await _paymentRepo.UpdatePayment(id, payment);
                return RedirectToAction(nameof(Index));
            }
            var rentals = await _rentalRepo.GetAllRentals();
            ViewData["RentalId"] = new SelectList(rentals, "RentalId", "RentalId", payment.RentalId);
            return View(payment);
        }

        // GET: Payments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var payment = await _paymentRepo.GetByIdWithIncludesAsync(id.Value);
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
            await _paymentRepo.DeletePayment(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
