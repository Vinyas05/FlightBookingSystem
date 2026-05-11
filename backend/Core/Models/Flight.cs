using System;

namespace FlightBooking.Backend.Models
{
    public class Flight
    {
        public int Id { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        
        public int AirlineId { get; set; }
        public Airline Airline { get; set; } = null!;
        
        public int RouteId { get; set; }
        public FlightRoute Route { get; set; } = null!;
        
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }
        public decimal BasePrice { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }
        public string Status { get; set; } = "Scheduled"; // Scheduled, Delayed, Cancelled, Completed
        
        public ICollection<Seat> Seats { get; set; } = new List<Seat>();
    }
}
