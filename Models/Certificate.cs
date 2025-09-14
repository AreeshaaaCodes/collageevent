namespace EventSphere.Models
{
    public class Certificate
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int UserId { get; set; }
        public string CertificateUrl { get; set; } = string.Empty;
        public decimal? FeeAmount { get; set; }
        public DateTime IssuedOn { get; set; } = DateTime.UtcNow;

        public virtual Event? Event { get; set; }
        public virtual User? User { get; set; }
    }
}


