using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class BookingPassenger
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
        
        [Required]
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string PassportNumber { get; set; } = string.Empty;
        
        public int SeatId { get; set; }
        public Seat Seat { get; set; } = null!;
        
        public string MealPreference { get; set; } = "None";
    }
}
