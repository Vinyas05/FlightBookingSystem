using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class SeatClass
    {
        public int Id { get; set; }
        [Required]
        public string ClassName { get; set; } = string.Empty; // Economy, Business, First
        public decimal PriceMultiplier { get; set; } = 1.0m;
        public string Description { get; set; } = string.Empty;
    }
}
