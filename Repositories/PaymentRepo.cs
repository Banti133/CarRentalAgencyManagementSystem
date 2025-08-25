using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public class PaymentRepo: IPayment
    {
        private readonly ApplicationDbContext _context;
        public PaymentRepo() { }
        public PaymentRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddPayment(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
        }
        public async Task<Payment?> GetPaymentById(int paymentId)
        {
            return await _context.Payments.FindAsync(paymentId);
        }
        public async Task<IEnumerable<Payment>> GetAllPayments()
        {
            return await _context.Payments.ToListAsync();
        }
        public async Task UpdatePayment(int id, Payment payment)
        {
            var existingPayment = await _context.Payments.FindAsync(id);
            if (existingPayment != null)
            {
                existingPayment.RentalId = payment.RentalId;
                existingPayment.Amount = payment.Amount;
                existingPayment.PaymentDate = payment.PaymentDate;
                existingPayment.PaymentMethod = payment.PaymentMethod;
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeletePayment(int paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
        }

    }
}
