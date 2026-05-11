using System;
using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.DTOs
{
    public class FlightDTO
    {
        [Required]
        public string FlightNumber { get; set; } = string.Empty;
        
        [Required]
        public int AirlineId { get; set; }
        
        [Required]
        public int RouteId { get; set; }
        
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal BasePrice { get; set; }
        public int TotalSeats { get; set; }
    }
}
