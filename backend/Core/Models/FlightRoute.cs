using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FlightBooking.Backend.Models
{
    public class FlightRoute
    {
        public int Id { get; set; }
        
        [Required]
        public int OriginAirportId { get; set; }
        [ForeignKey("OriginAirportId")]
        public Airport OriginAirport { get; set; } = null!;
        
        [Required]
        public int DestinationAirportId { get; set; }
        [ForeignKey("DestinationAirportId")]
        public Airport DestinationAirport { get; set; } = null!;
        
        public double DistanceKm { get; set; }
        public string EstimatedDuration { get; set; } = string.Empty; // e.g. "3h 45m"
        
        public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}
