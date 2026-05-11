using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Data;
using FlightBooking.Backend.Models;
using Microsoft.AspNetCore.Authorization;

namespace FlightBooking.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoutesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RoutesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlightRoute>>> GetRoutes()
        {
            return await _context.Routes
                .Include(r => r.OriginAirport)
                .Include(r => r.DestinationAirport)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<FlightRoute>> PostRoute(FlightRoute route)
        {
            _context.Routes.Add(route);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetRoutes), new { id = route.Id }, route);
        }
    }
}
