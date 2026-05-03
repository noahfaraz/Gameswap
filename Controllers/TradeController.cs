using gameshare.Models;
using GameSwap.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gameshare.Controllers
{
    public class TradeController : Controller
    {
        private readonly GameSwapContext _context;

        public TradeController(GameSwapContext context)
        {
            _context = context;
        }

        // GET: /Trade/Index — View all open trade listings
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            var listings = _context.TradeListings
                .Where(t => t.Status == "Open")
                .ToList();

            var games = _context.Games.ToList();
            var users = _context.Users.ToList();

            ViewBag.Games = games;
            ViewBag.Users = users;

            return View(listings);
        }

        // GET: /Trade/Create — Show create listing form
        public IActionResult Create()
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            ViewBag.Games = _context.Games.ToList();
            return View();
        }

        // POST: /Trade/Create — Save new listing
        [HttpPost]
        public IActionResult Create(TradeListing listing)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(listing.WantedGameTitle))
            {
                ViewBag.Error = "Please enter the game you want!";
                ViewBag.Games = _context.Games.ToList();
                return View(listing);
            }

            if (string.IsNullOrWhiteSpace(listing.Location))
            {
                ViewBag.Error = "Location is required!";
                ViewBag.Games = _context.Games.ToList();
                return View(listing);
            }


            listing.UserID = userId.Value;
            listing.Status = "Open";
            listing.DateCreated = DateTime.Now;

            _context.TradeListings.Add(listing);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // GET: /Trade/Details/5 — View a listing and its offers
        public IActionResult Details(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            var listing = _context.TradeListings.FirstOrDefault(t => t.TradeID == id);
            if (listing == null) return NotFound();

            var offers = _context.TradeOffers
                .Where(o => o.TradeID == id)
                .ToList();

            var games = _context.Games.ToList();
            var users = _context.Users.ToList();

            ViewBag.Listing = listing;
            ViewBag.Offers = offers;
            ViewBag.Games = games;
            ViewBag.Users = users;
            ViewBag.CurrentUserID = userId;

            return View();
        }

        // POST: /Trade/MakeOffer — Submit an offer on a listing
        [HttpPost]
        public IActionResult MakeOffer(int tradeId, int offeredGameID)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            var offer = new TradeOffer
            {
                TradeID = tradeId,
                OfferedByUserID = userId.Value,
                OfferedGameID = offeredGameID,
                Status = "Pending",
                DateOffered = DateTime.Now
            };

            _context.TradeOffers.Add(offer);
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = tradeId });
        }

        // POST: /Trade/AcceptOffer — Accept an offer
        [HttpPost]
        public IActionResult AcceptOffer(int offerId)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            var offer = _context.TradeOffers.FirstOrDefault(o => o.OfferID == offerId);
            if (offer == null) return NotFound();

            var listing = _context.TradeListings.FirstOrDefault(t => t.TradeID == offer.TradeID);
            if (listing == null) return NotFound();

            if (listing.UserID != userId.Value) return RedirectToAction("Index");

            offer.Status = "Accepted";

            var otherOffers = _context.TradeOffers
                .Where(o => o.TradeID == offer.TradeID && o.OfferID != offerId)
                .ToList();

            foreach (var o in otherOffers)
                o.Status = "Rejected";

            listing.Status = "Closed";      // close the listing
            _context.Entry(listing).State = EntityState.Modified;  // force EF to track it

            _context.SaveChanges();

            return RedirectToAction("Details", new { id = offer.TradeID });
        }


        // POST: /Trade/RejectOffer — Reject an offer
        [HttpPost]
        public IActionResult RejectOffer(int offerId)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null) return RedirectToAction("Login", "Account");

            var offer = _context.TradeOffers.FirstOrDefault(o => o.OfferID == offerId);
            if (offer == null) return NotFound();

            offer.Status = "Rejected";
            _context.SaveChanges();

            return RedirectToAction("Details", new { id = offer.TradeID });
        }
    }
}