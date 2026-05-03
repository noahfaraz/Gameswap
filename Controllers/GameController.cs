using Microsoft.AspNetCore.Mvc;
using GameSwap.Data;
using gameshare.Models;

namespace gameshare.Controllers
{
    public class GamesController : Controller
    {
        private readonly GameSwapContext _context;

        public GamesController(GameSwapContext context)
        {
            _context = context;
        }

        // GET: /Games
        public IActionResult Index()
        {
            var games = _context.Games.ToList();

            var ratings = _context.Reviews
                .GroupBy(r => r.GameID)
                .ToDictionary(
                    g => g.Key,
                    g => Math.Round(g.Average(r => r.Rating), 1)
                );

            ViewBag.Ratings = ratings;
            return View(games);
        }

        // GET: /Games/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Games/Add
        [HttpPost]
        public IActionResult Add(Game game, IFormFile imageFile)
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(game.Title))
            {
                ViewBag.Error = "Game title is required!";
                return View(game);
            }

            if (string.IsNullOrWhiteSpace(game.Genre))
            {
                ViewBag.Error = "Genre is required!";
                return View(game);
            }

            if (string.IsNullOrWhiteSpace(game.Platform))
            {
                ViewBag.Error = "Platform is required!";
                return View(game);
            }

            if (string.IsNullOrWhiteSpace(game.Description))
            {
                ViewBag.Error = "Description is required!";
                return View(game);
            }

            // Check length limits
            if (game.Title.Length > 100)
            {
                ViewBag.Error = "Title cannot exceed 100 characters!";
                return View(game);
            }

            if (game.Genre.Length > 50)
            {
                ViewBag.Error = "Genre cannot exceed 50 characters!";
                return View(game);
            }

            if (game.Platform.Length > 50)
            {
                ViewBag.Error = "Platform cannot exceed 50 characters!";
                return View(game);
            }

            if (game.Description.Length > 500)
            {
                ViewBag.Error = "Description cannot exceed 500 characters!";
                return View(game);
            }


            if (imageFile==null || imageFile.Length == 0)
            {
                ViewBag.Error = "Game image is required!";
                return View(game);
            }

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                Directory.CreateDirectory(uploadsFolder);
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.CopyTo(stream);
                }
                game.ImagePath = "/images/" + fileName;
            }




            _context.Games.Add(game);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}