namespace EventSphere.Models
{
    public class Gallery
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public string FileType { get; set; } = "image"; // image, video
        public string FileUrl { get; set; } = string.Empty;
        public int? UploadedBy { get; set; }
        public string? Caption { get; set; }
        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;

        public virtual Event? Event { get; set; }
        public virtual User? Uploader { get; set; }
    }
}
