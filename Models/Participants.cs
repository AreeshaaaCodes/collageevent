namespace EventSphere.Models
{
    public class Participants
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public bool Attended { get; set; }
        public DateTime MarkedOn { get; set; } = DateTime.UtcNow;

        public virtual Event? Event { get; set; }
        public virtual User? User { get; set; }
    }
}
