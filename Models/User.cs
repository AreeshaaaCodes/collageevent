using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;

namespace EventSphere.Models
{
    public class User
    {
        public int Id { get; set; } // This should be int

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Role { get; set; } // Admin, Organizer, Student

        public string Status { get; set; } = "Pending"; // Pending, Approved

        public string? Department { get; set; }
        public string? EnrollmentNo { get; set; }
        public string? Mobile { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
        public virtual ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();
        public virtual ICollection<Feedback> Feedback { get; set; } = new List<Feedback>();
    }
}
