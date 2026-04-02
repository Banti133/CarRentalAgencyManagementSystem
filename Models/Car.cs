using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }

        [Required]
        public string Make { get; set; } = string.Empty;  // ✅ FIX

        [Required]
        public string Model { get; set; } = string.Empty; // ✅ FIX

        [Required]
        public int Year { get; set; }

        [Required]
        public string LicensePlate { get; set; } = string.Empty; // ✅ FIX

        [Required]
        public decimal DailyRate { get; set; }

        public bool IsAvailable { get; set; }
    }
}