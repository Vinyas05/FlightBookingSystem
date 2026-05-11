using Microsoft.AspNetCore.SignalR;

namespace FlightBooking.Backend.Hubs
{
    public class FlightHub : Hub
    {
        public async Task SendFlightUpdate(string flightNumber, string status)
        {
            await Clients.All.SendAsync("ReceiveFlightUpdate", flightNumber, status);
        }

        public async Task NotifyBooking(string pnr)
        {
            await Clients.All.SendAsync("ReceiveNewBooking", pnr);
        }
    }
}
