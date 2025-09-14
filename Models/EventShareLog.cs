namespace EventSphere.Models
{
    public class EventShareLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public int EventId { get; set; }
        public string Platform { get; set; } = string.Empty;
        public string? ShareMessage { get; set; }
        public DateTime ShareTimestamp { get; set; } = DateTime.UtcNow;

        public virtual User? User { get; set; }
        public virtual Event? Event { get; set; }
    }
}


