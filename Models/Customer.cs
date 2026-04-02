using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;  // ✅ FIX

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty; // ✅ FIX

        [Required]
        public string Phone { get; set; } = string.Empty; // ✅ FIX

        [Required]
        public string LicenseNumber { get; set; } = string.Empty; // ✅ FIX
    }
}