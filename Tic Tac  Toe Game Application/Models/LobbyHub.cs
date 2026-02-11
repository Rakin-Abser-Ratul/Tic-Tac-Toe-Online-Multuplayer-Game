using Microsoft.AspNetCore.SignalR;
using Tic_Tac__Toe_Game_Application.Controllers;

namespace Tic_Tac__Toe_Game_Application.Models
{
    public class LobbyHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("RoomsUpdated", HomeController.Rooms);
            await base.OnConnectedAsync();
        }

        // Static helper to notify all lobby users from anywhere in the app
        public static async Task NotifyRoomChange(IHubContext<LobbyHub> context)
        {
            await context.Clients.All.SendAsync("RoomsUpdated", HomeController.Rooms);
        }
    }
}
