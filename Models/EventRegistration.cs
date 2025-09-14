using System;

namespace EventSphere.Models
{
    public class EventRegistration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public DateTime RegisteredOn { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "confirmed"; // confirmed, cancelled, waitlist

        public virtual Event Event { get; set; }
        public virtual User User { get; set; }
    }
}
