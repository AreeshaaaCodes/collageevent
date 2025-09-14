namespace EventSphere.Models
{
    public class EventRegistrations
    {
    public int Id { get; set; }
    public int EventId { get; set; }
    public Event Event { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public DateTime RegistrationDate { get; set; }
    public string Status { get; set; } // Registered Attended Cancelled
    public int StudentId { get; internal set; }
    public string AttendanceStatus { get; internal set; }
}
}
