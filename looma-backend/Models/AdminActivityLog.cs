namespace LoomaBackend.Models
{
    public class AdminActivityLog
    {
        public int Id { get; set; }
        public int AdminHierarchyId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string TargetType { get; set; } = string.Empty;
        public string TargetId { get; set; } = string.Empty;
        public string DetailsJson { get; set; } = "{}";
        public string? IpAddress { get; set; }
        public string? UserAgent { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual AdminHierarchy AdminHierarchy { get; set; } = null!;
    }
}
