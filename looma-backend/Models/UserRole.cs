namespace LoomaBackend.Models
{
    public class UserRole
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int? OrganizationId { get; set; }
        public int? DepartmentId { get; set; }
        public string? AssignedBy { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiresAt { get; set; }
        
        public virtual User User { get; set; } = null!;
        public virtual Role Role { get; set; } = null!;
        public virtual Organization? Organization { get; set; }
        public virtual Department? Department { get; set; }
    }
}
