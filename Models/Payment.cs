using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int RentalId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;   // ✅ FIX
        public string PaymentStatus { get; set; } = string.Empty;   // ✅ FIX

        // 🔥 Navigation (nullable is OK if relationship optional)
        public virtual Rental? Rental { get; set; }
    }
}