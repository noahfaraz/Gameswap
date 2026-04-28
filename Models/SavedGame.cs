using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace gameshare.Models
{
    public class SavedGame
    {
        [Key]
        public int SavedGameID { get; set; }

        public int UserID { get; set; }

        public int GameID { get; set; }

        public DateTime DateSaved { get; set; }

        [ForeignKey("UserID")]
        public User User { get; set; }

        [ForeignKey("GameID")]
        public Game Game { get; set; }
    }
}