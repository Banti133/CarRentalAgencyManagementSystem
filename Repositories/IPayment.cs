using CarRentalAgencyManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface IPayment
    {
        Task AddPayment(Payment payment);
        Task<Payment?> GetPaymentById(int paymentId);
        Task<IEnumerable<Payment>> GetAllPayments();
        Task<IEnumerable<Payment>> GetAllWithIncludesAsync();
        Task<Payment?> GetByIdWithIncludesAsync(int id);
        Task UpdatePayment(int id, Payment payment);
        Task DeletePayment(int paymentId);
    }
}
