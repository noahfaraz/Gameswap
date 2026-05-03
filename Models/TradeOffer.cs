using System.ComponentModel.DataAnnotations;

namespace gameshare.Models

{
    public class TradeOffer
    {

        [Key]
        public int OfferID { get; set; }
        public int TradeID { get; set; }
        public int OfferedByUserID { get; set; }
        public int OfferedGameID { get; set; }
        public string Status { get; set; }
        public DateTime DateOffered { get; set; }
    }
}