using System.ComponentModel.DataAnnotations;

namespace CarRentalAgencyManagementSystem.Models
{
    public class Car
    {
        [Key]
        public int CarId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        
        public string LicensePlate { get; set; }
        public decimal DailyRate { get; set; }
        public bool IsAvailable { get; set; }
       

    }
}
