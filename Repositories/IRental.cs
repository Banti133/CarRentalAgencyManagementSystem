using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface IRental
    {
        Task AddRental(Rental rental);
        Task<Rental?> GetRentalById(int rentalId);
        Task<IEnumerable<Rental>> GetAllRentals();
        Task<IEnumerable<Rental>> GetAllWithIncludesAsync();
        Task<Rental?> GetByIdWithIncludesAsync(int id);
        Task UpdateRental(int id, Rental rental);
        Task DeleteRental(int rentalId);
        Task<decimal> CalculateCostAsync(int rentalId);
    }
}
