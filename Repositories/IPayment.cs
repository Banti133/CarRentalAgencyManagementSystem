using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface IPayment
    {
        public Task AddPayment(Payment payment);
        public Task<Payment?> GetPaymentById(int paymentId);
        public Task<IEnumerable<Payment>> GetAllPayments();
        public Task UpdatePayment(int id, Payment payment);
        public Task DeletePayment(int paymentId);
    }
}
