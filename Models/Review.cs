namespace gameshare.Models
{
    public class Review
    {
        public int ReviewID { get; set; }
        public int GameID { get; set; }
        public int UserID { get; set; }
        public string ReviewText { get; set; }
        public int Rating { get; set; }

        public Game Game { get; set; }
        public User User { get; set; }
    }
}