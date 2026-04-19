namespace gameshare.Models
{
    public class ErrorViewModel //automatically made 
    { 
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
