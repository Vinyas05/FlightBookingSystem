using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Data;
using FlightBooking.Backend.Models;
using FlightBooking.Backend.DTOs;

namespace FlightBooking.Backend.Services
{
    public class FlightService : IFlightService
    {
        private readonly AppDbContext _context;

        public FlightService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Flight>> GetFlightsAsync(string? origin, string? destination)
        {
            var query = _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Route)
                    .ThenInclude(r => r.OriginAirport)
                .Include(f => f.Route)
                    .ThenInclude(r => r.DestinationAirport)
                .AsQueryable();

            if (!string.IsNullOrEmpty(origin))
            {
                query = query.Where(f => f.Route.OriginAirport.City.Contains(origin) || f.Route.OriginAirport.AirportCode.Contains(origin));
            }
            if (!string.IsNullOrEmpty(destination))
            {
                query = query.Where(f => f.Route.DestinationAirport.City.Contains(destination) || f.Route.DestinationAirport.AirportCode.Contains(destination));
            }

            if (string.IsNullOrEmpty(origin) && string.IsNullOrEmpty(destination))
            {
                query = query.OrderByDescending(f => f.Id).Take(100);
            }

            return await query.ToListAsync();
        }

        public async Task<Flight?> GetFlightByIdAsync(int id)
        {
            return await _context.Flights
                .Include(f => f.Airline)
                .Include(f => f.Route)
                    .ThenInclude(r => r.OriginAirport)
                .Include(f => f.Route)
                    .ThenInclude(r => r.DestinationAirport)
                .Include(f => f.Seats)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<Flight> CreateFlightAsync(FlightDTO flightDto)
        {
            var flight = new Flight
            {
                FlightNumber = flightDto.FlightNumber,
                AirlineId = flightDto.AirlineId,
                RouteId = flightDto.RouteId,
                DepartureTime = flightDto.DepartureTime,
                ArrivalTime = flightDto.ArrivalTime,
                BasePrice = flightDto.BasePrice,
                TotalSeats = flightDto.TotalSeats,
                AvailableSeats = flightDto.TotalSeats,
                Status = "Scheduled"
            };

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();

            return flight;
        }

        public async Task<Flight?> UpdateFlightAsync(int id, FlightDTO flightDto)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return null;

            flight.FlightNumber = flightDto.FlightNumber;
            flight.AirlineId = flightDto.AirlineId;
            flight.RouteId = flightDto.RouteId;
            flight.DepartureTime = flightDto.DepartureTime;
            flight.ArrivalTime = flightDto.ArrivalTime;
            flight.BasePrice = flightDto.BasePrice;
            flight.TotalSeats = flightDto.TotalSeats;

            await _context.SaveChangesAsync();
            return flight;
        }

        public async Task<bool> DeleteFlightAsync(int id)
        {
            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return false;

            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
