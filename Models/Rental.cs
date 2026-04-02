using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Rental
    {
        [Key]
        public int RentalId { get; set; }

        [Required]
        public int CarId { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public decimal TotalCosts { get; set; }

        public string Status { get; set; } = string.Empty;  // ✅ FIX

        // 🔥 Navigation (can be nullable OR required depending on DB)
        public virtual Car? Car { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}