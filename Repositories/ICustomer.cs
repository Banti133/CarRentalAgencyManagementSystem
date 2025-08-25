using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface ICustomer
    {
        Task AddCustomer(Customer customer);
        Task<Customer?> GetCustomerById(int customerId);
        Task<IEnumerable<Customer>> GetAllCustomers();
        Task UpdateCustomer(int id, Customer customer);
        Task DeleteCustomer(int customerId);
    }
}
