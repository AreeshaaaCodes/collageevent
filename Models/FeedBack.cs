using System;
using System.ComponentModel.DataAnnotations;

namespace EventSphere.Models
{
    public class Feedback
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        public string? Comments { get; set; }

        public int EventId { get; set; }
        public int UserId { get; set; }

        public DateTime SubmittedOn { get; set; } = DateTime.UtcNow;

        public virtual Event Event { get; set; }
        public virtual User User { get; set; }
    }
}
