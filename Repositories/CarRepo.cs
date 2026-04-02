using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using CarRentalAgencyManagementSystem.Data;

using CarRentalAgencyManagementSystem.Models;
namespace CarRentalAgencyManagementSystem.Repositories
{
    public class CarRepo: ICar
    {
        private readonly ApplicationDbContext _context;

        public CarRepo(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task AddCar(Car car)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
        }
        public async Task<Car?> GetCarById(int carId)
        {
            return await _context.Cars.FindAsync(carId);
        }
        public async Task<IEnumerable<Car>> GetAllCars()
        {
            return await _context.Cars.ToListAsync();
        }
        public async Task UpdateCar(int id, Car car)
        {
            var existingCar = await _context.Cars.FindAsync(id);
            if (existingCar != null)
            {
                existingCar.Make = car.Make;
                existingCar.Model = car.Model;
                existingCar.Year = car.Year;
                existingCar.LicensePlate = car.LicensePlate;
                existingCar.DailyRate = car.DailyRate;
                existingCar.IsAvailable = car.IsAvailable;
                await _context.SaveChangesAsync();
            }
        }
        public async Task DeleteCar(int carId)
        {
            var car = await _context.Cars.FindAsync(carId);
            if (car != null)
            {
                _context.Cars.Remove(car);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Car>> GetAllWithIncludesAsync()
        {
            return await _context.Cars.ToListAsync(); // No nav props on Car
        }

        public async Task<Car?> GetByIdWithIncludesAsync(int id)
        {
            return await _context.Cars.FindAsync(id);
        }
    }
}
