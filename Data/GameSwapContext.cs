using Microsoft.EntityFrameworkCore;
using gameshare.Models;

namespace GameSwap.Data
{
    public class GameSwapContext : DbContext
    {
        public GameSwapContext(DbContextOptions<GameSwapContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<SavedGame> SavedGames { get; set; }
        public DbSet<TradeListing> TradeListings { get; set; }
        public DbSet<TradeOffer> TradeOffers { get; set; }

    }
}