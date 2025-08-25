using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Rental
    {
        [Key]
        public int RentalId { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalCosts { get; set; }
        public string? Status { get; set; }
      
        public virtual Car? Car { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}
