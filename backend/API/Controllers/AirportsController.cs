using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Data;
using FlightBooking.Backend.Models;

namespace FlightBooking.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirportsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AirportsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var airports = await _context.Airports.CountAsync();
            var flights = await _context.Flights.CountAsync();
            var routes = await _context.Routes.CountAsync();
            return Ok(new { airports, flights, routes });
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Airport>>> GetAirports()
        {
            return await _context.Airports.ToListAsync();
        }
    }
}
