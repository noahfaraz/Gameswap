using System.ComponentModel.DataAnnotations;

namespace gameshare.Models
{
    public class TradeListing
    {
        [Key]
        public int TradeID { get; set; }
        public int UserID { get; set; }
        public int OfferedGameID { get; set; }
        public string WantedGameTitle { get; set; }
        public string Status { get; set; }
        public string Location { get; set; }
        public DateTime DateCreated { get; set; }
    }
}