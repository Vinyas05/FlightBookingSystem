using FlightBooking.Backend.DTOs;

namespace FlightBooking.Backend.Services
{
    public interface IAuthService
    {
        Task<(bool IsSuccess, string Message)> RegisterAsync(RegisterDTO request);
        Task<(bool IsSuccess, string Message, AuthResponseDTO? AuthResponse)> LoginAsync(LoginDTO request);
    }
}
