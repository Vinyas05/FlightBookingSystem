using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Models;
using FlightBooking.Backend.DTOs;
using FlightBooking.Backend.Services;
using FlightBooking.Backend.Data;

namespace FlightBooking.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlightsController : ControllerBase
    {
        private readonly IFlightService _flightService;
        private readonly AppDbContext _context;

        public FlightsController(IFlightService flightService, AppDbContext context)
        {
            _flightService = flightService;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flight>>> GetFlights([FromQuery] string? origin, [FromQuery] string? destination)
        {
            var flights = await _flightService.GetFlightsAsync(origin, destination);
            return Ok(flights);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Flight>> GetFlight(int id)
        {
            var flight = await _flightService.GetFlightByIdAsync(id);

            if (flight == null)
            {
                return NotFound();
            }

            return Ok(flight);
        }

        [HttpPost]
        public async Task<ActionResult<Flight>> PostFlight(FlightDTO flightDto)
        {
            var flight = await _flightService.CreateFlightAsync(flightDto);
            return CreatedAtAction(nameof(GetFlight), new { id = flight.Id }, flight);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlight(int id, FlightDTO flightDto)
        {
            var updatedFlight = await _flightService.UpdateFlightAsync(id, flightDto);
            if (updatedFlight == null) return NotFound();
            return Ok(updatedFlight);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            var result = await _flightService.DeleteFlightAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}/seats")]
        public async Task<ActionResult<IEnumerable<Seat>>> GetSeats(int id)
        {
            var seats = await _context.Seats
                .Include(s => s.SeatClass)
                .Where(s => s.FlightId == id)
                .ToListAsync();

            if (!seats.Any())
            {
                // Generate seats if they don't exist
                var seatClasses = await _context.SeatClasses.ToListAsync();
                var vipClass = seatClasses.FirstOrDefault(c => c.ClassName == "VIP");
                var firstClass = seatClasses.FirstOrDefault(c => c.ClassName == "First Class");
                var secondClass = seatClasses.FirstOrDefault(c => c.ClassName == "Second Class");

                var newSeats = new List<Seat>();
                char[] cols = { 'A', 'B', 'C', 'D', 'E', 'F' };

                // 2 Rows of VIP (2x2)
                for (int r = 1; r <= 2; r++)
                {
                    char[] firstCols = { 'A', 'B', 'E', 'F' };
                    foreach (var c in firstCols)
                    {
                        newSeats.Add(new Seat { FlightId = id, SeatNumber = $"{r}{c}", SeatClassId = vipClass?.Id ?? 0, IsAvailable = true });
                    }
                }

                // 3 Rows of First Class (6 abreast)
                for (int r = 3; r <= 5; r++)
                {
                    foreach (var c in cols)
                    {
                        newSeats.Add(new Seat { FlightId = id, SeatNumber = $"{r}{c}", SeatClassId = firstClass?.Id ?? 0, IsAvailable = true });
                    }
                }

                // 15 Rows of Second Class (6 abreast)
                for (int r = 6; r <= 20; r++)
                {
                    foreach (var c in cols)
                    {
                        newSeats.Add(new Seat { FlightId = id, SeatNumber = $"{r}{c}", SeatClassId = secondClass?.Id ?? 0, IsAvailable = true });
                    }
                }

                _context.Seats.AddRange(newSeats);
                await _context.SaveChangesAsync();
                
                // Fetch again with includes
                seats = await _context.Seats
                    .Include(s => s.SeatClass)
                    .Where(s => s.FlightId == id)
                    .ToListAsync();
            }

            return Ok(seats);
        }
    }
}
