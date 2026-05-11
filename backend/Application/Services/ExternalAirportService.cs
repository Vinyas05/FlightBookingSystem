using System.Net.Http.Json;
using System.Text.Json.Serialization;
using FlightBooking.Backend.Models;
using FlightBooking.Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightBooking.Backend.Services
{
    public interface IExternalAirportService
    {
        Task SyncAirportsAsync();
    }

    public class ExternalAirportService : IExternalAirportService
    {
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _context;

        public ExternalAirportService(HttpClient httpClient, AppDbContext context)
        {
            _httpClient = httpClient;
            _context = context;
        }

        public async Task SyncAirportsAsync()
        {
            // Only sync foundational data (Airports, Airlines, SeatClasses) if they are missing.
            // We NO LONGER generate mock flights automatically to allow for manual management.
            var hasNonIndian = await _context.Airports.AnyAsync(a => a.Country != "India");
            var airportCount = await _context.Airports.CountAsync();
            var seatClassCount = await _context.SeatClasses.CountAsync();
            var routeCount = await _context.Routes.CountAsync();



            if (!hasNonIndian && airportCount >= 50 && seatClassCount >= 3 && routeCount > 0) return;

            Console.WriteLine("Initializing foundational domestic network data...");
            
            // Clear old data to ensure clean state
            _context.BookingPassengers.RemoveRange(_context.BookingPassengers);
            _context.Payments.RemoveRange(_context.Payments);
            _context.Bookings.RemoveRange(_context.Bookings);
            _context.Seats.RemoveRange(_context.Seats);
            _context.Flights.RemoveRange(_context.Flights);
            _context.Routes.RemoveRange(_context.Routes);
            _context.Airports.RemoveRange(_context.Airports);
            
            await _context.SaveChangesAsync();

            // Verified working public dataset for airports
            var url = "https://raw.githubusercontent.com/algolia/datasets/master/airports/airports.json";
            
            try
            {
                var externalAirports = await _httpClient.GetFromJsonAsync<List<ExternalAirportDTO>>(url);
                
                if (externalAirports != null)
                {
                    var toAdd = externalAirports
                        .Where(a => !string.IsNullOrEmpty(a.Iata) && !string.IsNullOrEmpty(a.City) && a.Country == "India")
                        .Take(200)
                        .Select(a => new Airport
                        {
                            AirportName = a.Name,
                            AirportCode = a.Iata,
                            City = a.City,
                            Country = a.Country
                        }).ToList();

                    _context.Airports.AddRange(toAdd);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Successfully synced {toAdd.Count} Indian airports.");
                }

                // Sync Airlines
                if (!await _context.Airlines.AnyAsync())
                {
                    _context.Airlines.AddRange(new List<Airline>
                    {
                        new Airline { AirlineName = "Traavellio Air", AirlineCode = "TRV" },
                        new Airline { AirlineName = "Indigo Express", AirlineCode = "IND" },
                        new Airline { AirlineName = "Air India", AirlineCode = "AI" },
                        new Airline { AirlineName = "Vistara Connect", AirlineCode = "VST" }
                    });
                    await _context.SaveChangesAsync();
                }

                // Sync SeatClasses
                if (!await _context.SeatClasses.AnyAsync())
                {
                    _context.SeatClasses.AddRange(new List<SeatClass>
                    {
                        new SeatClass { ClassName = "Second Class", PriceMultiplier = 1.0m, Description = "Standard travel comfort" },
                        new SeatClass { ClassName = "First Class", PriceMultiplier = 2.5m, Description = "Premium comfort and service" },
                        new SeatClass { ClassName = "VIP", PriceMultiplier = 5.0m, Description = "Ultra-premium suite with maximum luxury" }
                    });
                    await _context.SaveChangesAsync();
                }

                // Sync Routes between major hubs if empty
                if (!await _context.Routes.AnyAsync())
                {
                    var majorCities = new[] { "Delhi", "Mumbai", "Bangalore", "Chennai", "Kolkata", "Hyderabad", "Ahmedabad", "Pune", "Kochi", "Goa" };
                    var hubs = await _context.Airports.Where(a => majorCities.Contains(a.City)).ToListAsync();
                    var random = new Random();
                    var routes = new List<FlightRoute>();

                    foreach (var origin in hubs)
                    {
                        foreach (var destination in hubs)
                        {
                            if (origin.Id == destination.Id) continue;
                            routes.Add(new FlightRoute
                            {
                                OriginAirportId = origin.Id,
                                DestinationAirportId = destination.Id,
                                DistanceKm = random.Next(500, 2500),
                                EstimatedDuration = $"{random.Next(1, 4)}h {random.Next(0, 59)}m"
                            });
                        }
                    }
                    _context.Routes.AddRange(routes);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Generated {routes.Count} major hub routes.");
                }
                
                Console.WriteLine("Foundational data initialized. Ready for manual flight management.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing data: {ex.Message}");
            }
        }

    }

    public class ExternalAirportDTO
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("iata_code")]
        public string Iata { get; set; } = string.Empty;
    }
}
