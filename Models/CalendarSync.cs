namespace EventSphere.Models
{
    public class CalendarSync
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int EventId { get; set; }
        public string CalendarType { get; set; } = string.Empty; // Google, Outlook, Apple
        public DateTime SyncTimestamp { get; set; } = DateTime.UtcNow;
        public string? CalendarUrl { get; set; }

        public virtual User? User { get; set; }
        public virtual Event? Event { get; set; }
    }
}


