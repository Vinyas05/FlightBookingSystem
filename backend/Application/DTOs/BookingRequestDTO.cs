using System.ComponentModel.DataAnnotations;

namespace FlightBooking.Backend.DTOs
{
    public class BookingRequestDTO
    {
        [Required]
        public int FlightId { get; set; }
        
        [Required]
        public List<PassengerDTO> Passengers { get; set; } = new();
    }

    public class PassengerDTO
    {
        [Required]
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string PassportNumber { get; set; } = string.Empty;
        public int SeatId { get; set; }
        public string MealPreference { get; set; } = "None";
    }
}
