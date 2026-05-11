using Microsoft.EntityFrameworkCore;
using FlightBooking.Backend.Data;
using FlightBooking.Backend.Models;
using FlightBooking.Backend.DTOs;

namespace FlightBooking.Backend.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _context;

        public BookingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetUserBookingsAsync(int userId)
        {
            return await _context.Bookings
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Airline)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.OriginAirport)
                .Include(b => b.Flight)
                    .ThenInclude(f => f.Route)
                        .ThenInclude(r => r.DestinationAirport)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }

        public async Task<Booking> CreateBookingAsync(int userId, BookingRequestDTO request)
        {
            var flight = await _context.Flights.FindAsync(request.FlightId);
            if (flight == null)
                throw new ArgumentException("Flight not found.");

            if (flight.AvailableSeats < request.Passengers.Count)
                throw new InvalidOperationException("Not enough seats available.");

            decimal totalAmount = 0;
            var booking = new Booking
            {
                UserId = userId,
                FlightId = request.FlightId,
                PNRNumber = GeneratePNR(),
                NumberOfPassengers = request.Passengers.Count,
                Status = "Confirmed",
                PaymentStatus = "Successful",
                BookingDate = DateTime.UtcNow
            };

            foreach (var pDto in request.Passengers)
            {
                var seat = await _context.Seats
                    .Include(s => s.SeatClass)
                    .FirstOrDefaultAsync(s => s.Id == pDto.SeatId);

                if (seat == null || !seat.IsAvailable)
                    throw new InvalidOperationException($"Seat {pDto.SeatId} is no longer available.");

                // Mark seat as taken
                seat.IsAvailable = false;
                
                // Calculate price for this seat
                decimal seatPrice = flight.BasePrice * (seat.SeatClass?.PriceMultiplier ?? 1.0m);
                totalAmount += seatPrice;

                booking.Passengers.Add(new BookingPassenger
                {
                    FullName = pDto.FullName,
                    Age = pDto.Age,
                    Gender = pDto.Gender,
                    PassportNumber = pDto.PassportNumber,
                    SeatId = pDto.SeatId,
                    MealPreference = pDto.MealPreference
                });
            }

            booking.TotalAmount = totalAmount;
            flight.AvailableSeats -= request.Passengers.Count;

            booking.Payments.Add(new Payment
            {
                Amount = totalAmount,
                PaymentMethod = "Dummy Card",
                TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 10).ToUpper(),
                Status = "Success",
                PaymentDate = DateTime.UtcNow
            });

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return booking;
        }

        private string GeneratePNR()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Flight)
                .Include(b => b.User)
                .Include(b => b.Passengers)
                .OrderByDescending(b => b.Id)
                .ToListAsync();
        }

        public async Task<object> GetAdminStatsAsync()
        {
            var totalBookings = await _context.Bookings.CountAsync();
            var totalRevenue = await _context.Bookings.SumAsync(b => (decimal?)b.TotalAmount) ?? 0m;
            var activeFlights = await _context.Flights.CountAsync();
            var totalUsers = await _context.Users.CountAsync();

            return new
            {
                TotalBookings = totalBookings,
                TotalRevenue = totalRevenue,
                ActiveFlights = activeFlights,
                TotalUsers = totalUsers
            };
        }
    }
}
