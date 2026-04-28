using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using GameSwap.Data;
using gameshare.Models;
using System.Linq;
using System;

namespace GameSwap.Controllers
{
    public class ProfileController : Controller
    {
        private readonly GameSwapContext _context;

        public ProfileController(GameSwapContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var savedGames = _context.SavedGames
                .Where(x => x.UserID == userId)
                .Join(_context.Games,
                    sg => sg.GameID,
                    g => g.GameID,
                    (sg, g) => new
                    {
                        sg.SavedGameID,
                        sg.DateSaved,
                        g.GameID,
                        g.Title,
                        g.Platform,
                        g.ImagePath
                    })
                .ToList();

            var reviews = _context.Reviews
                .Where(r => r.UserID == userId)
                .Join(_context.Games,
                    r => r.GameID,
                    g => g.GameID,
                    (r, g) => new
                    {
                        g.Title,
                        r.Rating,
                        r.ReviewText
                    })
                .ToList();

            ViewBag.SavedGames = savedGames;
            ViewBag.Reviews = reviews;

            return View();
        }

        [HttpPost]
        public IActionResult SaveGame(int gameId)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            bool exists = _context.SavedGames
                .Any(x => x.UserID == userId && x.GameID == gameId);

            if (!exists)
            {
                _context.SavedGames.Add(new SavedGame
                {
                    UserID = userId.Value,
                    GameID = gameId,
                    DateSaved = DateTime.Now
                });

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UnsaveGame(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");

            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var item = _context.SavedGames
                .FirstOrDefault(x => x.SavedGameID == id && x.UserID == userId);

            if (item != null)
            {
                _context.SavedGames.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}