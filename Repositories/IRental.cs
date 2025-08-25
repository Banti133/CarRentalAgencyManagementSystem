using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface IRental
    {
        public Task AddRental(Rental rental);
        public Task<Rental?> GetRentalById(int rentalId);
        public Task<IEnumerable<Rental>> GetAllRentals();
        public Task UpdateRental(int id, Rental rental);
        public Task DeleteRental(int rentalId);
        //public Task<decimal> CalculateCost(int rentalId);
    }
}
