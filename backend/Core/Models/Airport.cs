using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class Airport
    {
        public int Id { get; set; }
        [Required]
        public string AirportName { get; set; } = string.Empty;
        [Required]
        public string AirportCode { get; set; } = string.Empty; // e.g. JFK, LHR
        [Required]
        public string City { get; set; } = string.Empty;
        [Required]
        public string Country { get; set; } = string.Empty;
    }
}
