using Microsoft.AspNetCore.Mvc;
using Tic_Tac__Toe_Game_Application.Models;
using Microsoft.AspNetCore.Http; // Needed for Session

namespace Tic_Tac__Toe_Game_Application.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------- SHOW LOGIN FORM ----------------
        [HttpGet]
        public IActionResult Login()
        {
            // If already logged in, redirect to Lobby
            var existingPlayer = HttpContext.Session.GetString("PlayerName");
            if (!string.IsNullOrEmpty(existingPlayer))
            {
                return RedirectToAction("Lobby", "Home");
            }

            return View();
        }

        // ---------------- HANDLE LOGIN POST ----------------
        [HttpPost]
        public IActionResult Login(string Name)
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ModelState.AddModelError("", "Name is required");
                return View();
            }

            // Check if player exists in database
            var player = _context.Players.FirstOrDefault(p => p.Name == Name);

            if (player == null)
            {
                // New player → create default stats
                player = new PlayerInfoModel
                {
                    Name = Name,
                    MatchesPlayed = 0,
                    Wins = 0,
                    Loses = 0,
                    Draws = 0
                };
                _context.Players.Add(player);
                _context.SaveChanges();
            }

            // Save player name in Session (persistent across pages)
            HttpContext.Session.SetString("PlayerName", player.Name);

            // Redirect to Lobby in HomeController
            return RedirectToAction("Lobby", "Home");
        }

        // ---------------- LOGOUT ----------------
        [HttpPost]
        public IActionResult Logout()
        {
            // Clear session
            HttpContext.Session.Clear();

            // Redirect to Login page
            return RedirectToAction("Login");
        }
    }
}
