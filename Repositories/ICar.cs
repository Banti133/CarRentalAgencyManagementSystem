using CarRentalAgencyManagementSystem.Models;

namespace CarRentalAgencyManagementSystem.Repositories
{
    public interface ICar
    {
        Task AddCar(Car car);
        Task<Car?> GetCarById(int carId);
        Task<IEnumerable<Car>> GetAllCars();

        Task UpdateCar(int id, Car car);
        Task DeleteCar(int carId);
    }
}
