namespace GameSwap.Models
{
    public class Game
    {
        public int GameID { get; set; }
        public string Title { get; set; }
        public string? Genre { get; set; }
        public string? Platform { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }


    }
}