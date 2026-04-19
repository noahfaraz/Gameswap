namespace gameshare.Models
{
    public class User //used anywhere as public in project and each user has these things
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string? Role { get; set; }
    }
}