using Microsoft.AspNetCore.Mvc;
using FlightBooking.Backend.DTOs;
using FlightBooking.Backend.Services;

namespace FlightBooking.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO request)
        {
            var (isSuccess, message) = await _authService.RegisterAsync(request);
            if (!isSuccess)
            {
                return BadRequest(message);
            }

            return Ok(new { message });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO request)
        {
            var (isSuccess, message, authResponse) = await _authService.LoginAsync(request);
            if (!isSuccess)
            {
                return Unauthorized(message);
            }

            return Ok(authResponse);
        }
    }
}
