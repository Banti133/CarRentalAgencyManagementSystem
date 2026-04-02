using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public class PaymentRepo : IPayment
    {
        private readonly ApplicationDbContext _context;

        public PaymentRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ CREATE
        public async Task AddPayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();
        }

        // ✅ READ (Single)
        public async Task<Payment?> GetPaymentById(int paymentId)
        {
            return await _context.Payments.FindAsync(paymentId);
        }

        // ✅ READ (All)
        public async Task<IEnumerable<Payment>> GetAllPayments()
        {
            return await _context.Payments.AsNoTracking().ToListAsync();
        }

        // ✅ UPDATE
        public async Task UpdatePayment(int id, Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            var existingPayment = await _context.Payments.FindAsync(id);

            if (existingPayment == null)
                throw new KeyNotFoundException($"Payment with ID {id} not found.");

            // Update fields
            existingPayment.RentalId = payment.RentalId;
            existingPayment.Amount = payment.Amount;
            existingPayment.PaymentDate = payment.PaymentDate;
            existingPayment.PaymentMethod = payment.PaymentMethod;

            await _context.SaveChangesAsync();
        }

        // ✅ DELETE
        public async Task DeletePayment(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);

            if (payment == null)
                throw new KeyNotFoundException($"Payment with ID {paymentId} not found.");

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
        }

        // ✅ READ WITH RELATIONS (Optimized)
        public async Task<IEnumerable<Payment>> GetAllWithIncludesAsync()
        {
            return await _context.Payments
                .Include(p => p.Rental!)              // 🔥 null-forgiving fix
                    .ThenInclude(r => r.Car)
                .Include(p => p.Rental!)
                    .ThenInclude(r => r.Customer)
                .AsNoTracking()
                .ToListAsync();
        }

        // ✅ READ SINGLE WITH RELATIONS
        public async Task<Payment?> GetByIdWithIncludesAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Rental!)              // 🔥 null-forgiving fix
                    .ThenInclude(r => r.Car)
                .Include(p => p.Rental!)
                    .ThenInclude(r => r.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PaymentId == id);
        }
    }
}