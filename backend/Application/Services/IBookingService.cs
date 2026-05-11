using FlightBooking.Backend.Models;
using FlightBooking.Backend.DTOs;

namespace FlightBooking.Backend.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId);
        Task<Booking> CreateBookingAsync(int userId, BookingRequestDTO request);
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<object> GetAdminStatsAsync();
    }
}
