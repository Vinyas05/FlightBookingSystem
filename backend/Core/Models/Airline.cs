using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class Airline
    {
        public int Id { get; set; }
        [Required]
        public string AirlineName { get; set; } = string.Empty;
        [Required]
        public string AirlineCode { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        
        public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}
