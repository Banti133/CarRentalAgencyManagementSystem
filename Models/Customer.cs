using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string LicenseNumber { get; set; }
    }
}
