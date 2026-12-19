namespace PatilDealership.Models
{
    public class Inquiry
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? CarName { get; set; }
        public DateTime? PreferredDateTime { get; set; }
        public string? Comments { get; set; }
        public string Type { get; set; } = "Contact"; // "Contact" or "Meeting"
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

}