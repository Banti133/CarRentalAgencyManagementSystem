using CarRentalAgencyManagementSystem.Data;
using CarRentalAgencyManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public class RentalRepo: IRental
    {
        private readonly ApplicationDbContext _context;
        public RentalRepo()
        {
        }
        public RentalRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddRental(Rental rental)
        {
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();
        }
        public async Task<Rental?> GetRentalById(int rentalId)
        {
            return await _context.Rentals.FindAsync(rentalId);
        }
        public async Task<IEnumerable<Rental>> GetAllRentals()
        {
            return await _context.Rentals.ToListAsync();
        }
        public async Task UpdateRental(int id, Rental rental)
        {
            var existingRental = await _context.Rentals.FindAsync(id);
            if (existingRental != null)
            {
                existingRental.CarId = rental.CarId;
                existingRental.CustomerId = rental.CustomerId;
                existingRental.StartDate = rental.StartDate;
                existingRental.EndDate = rental.EndDate;
                existingRental.TotalCosts = rental.TotalCosts;
                existingRental.Status = rental.Status;

                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteRental(int rentalId)
        {
            var rental = await _context.Rentals.FindAsync(rentalId);
            if (rental != null)
            {
                _context.Rentals.Remove(rental);
                await _context.SaveChangesAsync();
            }
        }
        //public async Task<decimal> CalculateCost(int rentalId)
        //{
        //    var rental = await _context.Rentals
        //        .Include(r => r.Car)
        //        .FirstOrDefaultAsync(r => r.RentalId == rentalId);
        //    if (rental == null || rental.Car == null)
        //    {
        //        throw new Exception("Rental or associated car not found.");
        //    }
        //    var daysRented = (rental.EndDate - rental.StartDate).Days;
        //    if (daysRented <= 0)
        //    {
        //        throw new Exception("Invalid rental period.");
        //    }
        //    return daysRented * rental.Car.DailyRate;
        //}
    }
}
