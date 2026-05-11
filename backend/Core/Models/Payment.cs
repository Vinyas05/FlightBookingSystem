using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Stripe, Razorpay, Points
        public string TransactionId { get; set; } = string.Empty;
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending"; // Pending, Success, Failed
    }
}
