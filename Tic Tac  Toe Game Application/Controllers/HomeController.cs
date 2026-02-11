using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Tic_Tac__Toe_Game_Application.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Tic_Tac__Toe_Game_Application.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<LobbyHub> _lobbyHub;
        private readonly IHubContext<GameHub> _gameHub;

        public static List<GameRoomModel> Rooms = new();
        public static Dictionary<string, TicTacToeModel> Games = new();
        public static Dictionary<string, Dictionary<string, string>> Players = new();

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, IHubContext<LobbyHub> lobbyHub, IHubContext<GameHub> gameHub)
        {
            _logger = logger;
            _context = context;
            _lobbyHub = lobbyHub;
            _gameHub = gameHub;
        }

        public IActionResult Lobby()
        {
            var playerName = HttpContext.Session.GetString("PlayerName");
            if (string.IsNullOrEmpty(playerName)) return RedirectToAction("Login", "Account");
            ViewBag.PlayerName = playerName;
            return View(Rooms);
        }

        [HttpPost]
        public async Task<IActionResult> CreateRoom()
        {
            var playerName = HttpContext.Session.GetString("PlayerName");
            if (string.IsNullOrEmpty(playerName)) return Json(new { error = "Not logged in" });

            var roomId = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();
            Rooms.Add(new GameRoomModel { RoomId = roomId, CreatedBy = playerName, PlayerCount = 1 });

            Games[roomId] = new TicTacToeModel
            {
                RoomId = roomId,
                PlayerXName = playerName,
                Board = new string[9] { "", "", "", "", "", "", "", "", "" },
                CurrentPlayer = "X"
            };
            Players[roomId] = new Dictionary<string, string> { { playerName, "X" } };

            await _lobbyHub.Clients.All.SendAsync("RoomsUpdated", Rooms);
            return Json(new { roomId, player = "X" });
        }

        [HttpPost]
        public async Task<IActionResult> JoinRoom(string roomId)
        {
            var playerName = HttpContext.Session.GetString("PlayerName");
            if (string.IsNullOrEmpty(playerName)) return Json(new { error = "Not logged in" });

            var room = Rooms.FirstOrDefault(r => r.RoomId == roomId);
            if (room == null) return Json(new { error = "Room does not exist" });

            if (Players.ContainsKey(roomId) && Players[roomId].ContainsKey(playerName))
                return Json(new { roomId, player = Players[roomId][playerName] });

            if (room.PlayerCount >= 2) return Json(new { error = "Room is full" });

            if (Games.TryGetValue(roomId, out var game))
            {
                string symbol = string.IsNullOrEmpty(game.PlayerXName) ? "X" : "O";

                if (symbol == "X") game.PlayerXName = playerName;
                else game.PlayerOName = playerName;

                room.PlayerCount++;
                Players[roomId][playerName] = symbol;

                await _lobbyHub.Clients.All.SendAsync("RoomsUpdated", Rooms);
                return Json(new { roomId, player = symbol });
            }
            return Json(new { error = "Game logic error" });
        }

        public IActionResult Game(string gameId)
        {
            var playerName = HttpContext.Session.GetString("PlayerName");
            if (!Games.ContainsKey(gameId) || !Players[gameId].ContainsKey(playerName)) return RedirectToAction("Lobby");

            var game = Games[gameId];
            string symbol = Players[gameId][playerName];

            ViewBag.Symbol = symbol;
            ViewBag.GameId = gameId;

            return View(symbol == "X" ? "GameX" : "GameO", game);
        }
        public async Task<IActionResult> Profile()
        {
            var playerName = HttpContext.Session.GetString("PlayerName");

            if (string.IsNullOrEmpty(playerName))
            {
                return RedirectToAction("Login", "Account");
            }

            var player = await _context.Players.FirstOrDefaultAsync(p => p.Name == playerName);

            if (player == null)
            {
                return NotFound();
            }

            return View(player);
        }
    }
}