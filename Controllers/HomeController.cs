using System.Diagnostics;
using gameshare.Models;
using GameSwap.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gameshare.Controllers
{
    public class HomeController : Controller
    {
        private readonly GameSwapContext _context;

        public HomeController(GameSwapContext _context)
        {
            this._context = _context;
        }

        public IActionResult Index()
        {
         ViewBag.TotalGames = _context.Games.Count();
           ViewBag.TotalReviews = _context.Reviews.Count();
       ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalTrades = ViewBag.TotalTrades = _context.TradeListings.Count(t => t.Status == "Open");

            var trendingGames = _context.Games
  .OrderByDescending(g => _context.Reviews
    .Count(r => r.GameID == g.GameID))
    .Take(6)
     .ToList();

            ViewBag.TrendingGames = trendingGames;

     var ratings = _context.Reviews
                .GroupBy(r => r.GameID)
               .ToDictionary(g => g.Key, g => g.Average(r => r.Rating));
            ViewBag.Ratings = ratings;



            var recentActivity = _context.Reviews
       .OrderByDescending(r => r.ReviewText)
       .Take(5)
       .Select(r => $"{r.User.Username} reviewed {r.Game.Title}")
       .ToList();

            ViewBag.RecentActivity = recentActivity;


            return View();
        }

        public IActionResult Search(string query)
        {
            var users = _context.Users
                .Where(u => u.Username.Contains(query))
                .ToList();

            ViewBag.Query = query;
            ViewBag.Results = users;

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}