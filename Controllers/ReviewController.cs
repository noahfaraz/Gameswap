using Microsoft.AspNetCore.Mvc;
using GameSwap.Data;
using gameshare.Models;

namespace gameshare.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly GameSwapContext _context;

        public ReviewsController(GameSwapContext context)
        {
            _context = context;
        }

        // GET: /Reviews/Game/5
        public IActionResult Game(int id)
        {
            var game = _context.Games.FirstOrDefault(g => g.GameID == id);
            if (game == null) return NotFound();

            var reviews = _context.Reviews
                .Where(r => r.GameID == id)
                .ToList();

            var reviewsWithUsers = reviews.Select(r => new ReviewViewModel
            {
                Review = r,
                Username = _context.Users
                    .FirstOrDefault(u => u.UserID == r.UserID)
                    .Username ?? "Unknown"
            }).ToList();

            ViewBag.Game = game;
            ViewBag.Reviews = reviewsWithUsers;
            ViewBag.AverageRating = reviews.Any()
                ? Math.Round(reviews.Average(r => r.Rating), 1)
                : 0;

            return View(reviewsWithUsers);
        }

        // GET: /Reviews/Add/5
        public IActionResult Add(int id)
        {
            ViewBag.GameID = id;
            return View();
        }

        // POST: /Reviews/Add/5
        [HttpPost]
        public IActionResult Add(Review review)
        {

            if (string.IsNullOrWhiteSpace(review.ReviewText))
            {
                ViewBag.GameID = review.GameID;
                ViewBag.Error = "Review text cannot be empty!";
                return View();
            }

            if (review.ReviewText.Length > 1000)
            {
                ViewBag.GameID = review.GameID;
                ViewBag.Error = "Review text cannot exceed 1000 characters!";
                return View();
            }
            _context.Reviews.Add(review);
            _context.SaveChanges();
            return RedirectToAction("Game", new { id = review.GameID });
        }
    }
}