using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using CarRentalAgencyManagementSystem.Data;

using CarRentalAgencyManagementSystem.Models;
namespace CarRentalAgencyManagementSystem.Repositories
{
    public class CustomerRepo: ICustomer
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
        }
        public async Task<Customer?> GetCustomerById(int customerId)
        {
            return await _context.Customers.FindAsync(customerId);
        }
        public async Task<IEnumerable<Customer>> GetAllCustomers()
        {
            return await _context.Customers.ToListAsync();
        }
        public async Task UpdateCustomer(int id, Customer customer)
        {
            var existingCustomer = await _context.Customers.FindAsync(id);
            if (existingCustomer != null)
            {
                existingCustomer.Name = customer.Name;
                existingCustomer.Email = customer.Email;
                existingCustomer.Phone = customer.Phone;
                existingCustomer.LicenseNumber = customer.LicenseNumber;
                
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteCustomer(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Customer>> GetAllWithIncludesAsync()
        {
            return await _context.Customers.ToListAsync(); // Add .Include(r => r.Rentals) if needed
        }

        public async Task<Customer?> GetByIdWithIncludesAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }
    }
}
