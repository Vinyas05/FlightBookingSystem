using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        
        [Required]
        public string SeatNumber { get; set; } = string.Empty; // e.g. 12A
        
        public int SeatClassId { get; set; }
        public SeatClass SeatClass { get; set; } = null!;
        
        public bool IsAvailable { get; set; } = true;
        public bool IsWindowSeat { get; set; }
        public bool IsAisleSeat { get; set; }
    }
}
