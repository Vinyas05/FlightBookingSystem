using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Data;
using FlightBooking.Backend.Models;

namespace FlightBooking.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeatClassesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SeatClassesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeatClass>>> GetSeatClasses()
        {
            return await _context.SeatClasses.ToListAsync();
        }
    }
}
