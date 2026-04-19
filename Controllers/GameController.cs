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