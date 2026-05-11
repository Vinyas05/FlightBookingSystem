using System;

namespace FlightBooking.Backend.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        
        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        
        public string PNRNumber { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; } = DateTime.UtcNow;
        public int NumberOfPassengers { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // Confirmed, Pending, Cancelled, Refunded
        public string PaymentStatus { get; set; } = "Unpaid";
        
        public ICollection<BookingPassenger> Passengers { get; set; } = new List<BookingPassenger>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
