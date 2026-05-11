using FlightBooking.Backend.Models;
using FlightBooking.Backend.DTOs;

namespace FlightBooking.Backend.Services
{
    public interface IFlightService
    {
        Task<IEnumerable<Flight>> GetFlightsAsync(string? origin, string? destination);
        Task<Flight?> GetFlightByIdAsync(int id);
        Task<Flight> CreateFlightAsync(FlightDTO flightDto);
        Task<Flight?> UpdateFlightAsync(int id, FlightDTO flightDto);
        Task<bool> DeleteFlightAsync(int id);
    }
}
