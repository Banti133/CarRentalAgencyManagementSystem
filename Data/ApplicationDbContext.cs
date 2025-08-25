using Microsoft.EntityFrameworkCore;

namespace CarRentalAgencyManagementSystem.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<CarRentalAgencyManagementSystem.Models.Car> Cars { get; set; }
        public DbSet<CarRentalAgencyManagementSystem.Models.Customer> Customers { get; set; }
        public DbSet<CarRentalAgencyManagementSystem.Models.Rental> Rentals { get; set; }
        public DbSet<CarRentalAgencyManagementSystem.Models.Payment> Payments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Additional configuration can be added here if needed
        }

    }
}
