using System.ComponentModel.DataAnnotations;

namespace EventSphere.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; }

        public int OrganizerId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public int? MaxAttendees { get; set; }


        public string? Category { get; set; }
        public string? Venue { get; set; }
        public bool WaitlistEnabled { get; set; } = true;

        // Navigation properties
        public virtual User Organizer { get; set; }
        public virtual ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
        public virtual ICollection<Feedback> Feedback { get; set; } = new List<Feedback>();
        public virtual ICollection<Gallery> Galleries { get; set; } = new List<Gallery>();
    }
}
   
