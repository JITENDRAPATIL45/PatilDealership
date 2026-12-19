namespace PatilDealership.Models
{
    public class MeetingBooking
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? CarName { get; set; }
        public DateTime? PreferredDateTime { get; set; }
        public string? Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}