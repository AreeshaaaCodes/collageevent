namespace EventSphere.Models
{
    public class SavedMedia
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int GalleryId { get; set; }
        public DateTime SavedOn { get; set; } = DateTime.UtcNow;

        public virtual User? User { get; set; }
        public virtual Gallery? Gallery { get; set; }
    }
}
