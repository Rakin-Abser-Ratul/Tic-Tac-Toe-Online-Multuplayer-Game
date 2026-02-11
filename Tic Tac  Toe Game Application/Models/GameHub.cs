using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Tic_Tac__Toe_Game_Application.Controllers;
using Tic_Tac__Toe_Game_Application.Models;
using System.Collections.Concurrent;

namespace Tic_Tac__Toe_Game_Application.Models
{
    public class GameHub : Hub
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<LobbyHub> _lobbyContext;
        private static readonly ConcurrentDictionary<string, string> _userRooms = new();

        public GameHub(ApplicationDbContext context, IHubContext<LobbyHub> lobbyContext)
        {
            _context = context;
            _lobbyContext = lobbyContext;
        }

        public async Task JoinGame(string gameId)
        {
            // Important: Track the connection ID to the room ID
            _userRooms[Context.ConnectionId] = gameId;

            // Add them to the group
            await Groups.AddToGroupAsync(Context.ConnectionId, gameId);

            if (HomeController.Games.TryGetValue(gameId, out var game))
            {
                var pX = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerXName);
                var pO = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerOName);

                // Force an update to EVERYONE in the group immediately
                await Clients.Group(gameId).SendAsync("UpdateBoard", game, pX, pO);
            }
        }

        public async Task MakeMove(string gameId, int index, string symbol)
        {
            if (HomeController.Games.TryGetValue(gameId, out var game))
            {
                if (game.MakeMove(index, symbol))
                {
                    var pX = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerXName);
                    var pO = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerOName);
                    if (game.Winner != null) await UpdateDatabaseStats(game, pX, pO);
                    await Clients.Group(gameId).SendAsync("UpdateBoard", game, pX, pO);
                }
            }
        }

        public async Task ResetGame(string gameId)
        {
            if (HomeController.Games.TryGetValue(gameId, out var game))
            {
                game.ResetBoard();
                var pX = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerXName);
                var pO = await _context.Players.FirstOrDefaultAsync(p => p.Name == game.PlayerOName);
                await Clients.Group(gameId).SendAsync("UpdateBoard", game, pX, pO);
                await Clients.Group(gameId).SendAsync("GameStarted");
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            if (_userRooms.TryRemove(Context.ConnectionId, out var gameId))
            {
                var room = HomeController.Rooms.FirstOrDefault(r => r.RoomId == gameId);
                if (room != null)
                {
                    room.PlayerCount = Math.Max(0, room.PlayerCount - 1);
                    if (room.PlayerCount <= 0)
                    {
                        HomeController.Rooms.Remove(room);
                        HomeController.Games.Remove(gameId);
                        HomeController.Players.Remove(gameId);
                    }
                    else
                    {
                        if (HomeController.Games.TryGetValue(gameId, out var game))
                        {
                            game.ResetBoard();
                            // Clear the slot of the player who isn't there anymore
                            var remainingName = HomeController.Players[gameId].Keys.FirstOrDefault(k => k != null);
                            if (game.PlayerXName != remainingName) game.PlayerXName = null;
                            else game.PlayerOName = null;

                            // Cleanup Player dict
                            var leftPlayer = HomeController.Players[gameId].Keys.FirstOrDefault(k => k != remainingName);
                            if (leftPlayer != null) HomeController.Players[gameId].Remove(leftPlayer);
                        }
                        await Clients.Group(gameId).SendAsync("OpponentLeft");
                    }
                    await _lobbyContext.Clients.All.SendAsync("RoomsUpdated", HomeController.Rooms);
                }
            }
            await base.OnDisconnectedAsync(exception);
        }
        private async Task UpdateDatabaseStats(TicTacToeModel game, PlayerInfoModel pX, PlayerInfoModel pO)
        {
            if (pX != null && pO != null)
            {
                pX.MatchesPlayed++; pO.MatchesPlayed++;
                if (game.Winner == "X") { pX.Wins++; pO.Loses++; }
                else if (game.Winner == "O") { pO.Wins++; pX.Loses++; }
                else if (game.Winner == "Draw") { pX.Draws++; pO.Draws++; }
                await _context.SaveChangesAsync();
            }
        }
    }
}