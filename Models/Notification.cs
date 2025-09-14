using System;

namespace EventSphere.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string Message { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }

        public virtual User? User { get; set; }
    }
}
