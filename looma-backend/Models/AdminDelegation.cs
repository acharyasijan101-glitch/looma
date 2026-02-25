namespace LoomaBackend.Models
{
    public class AdminDelegation
    {
        public int Id { get; set; }
        public int DelegatorId { get; set; }
        public int DelegateId { get; set; }
        public int PermissionId { get; set; }
        public string ScopeJson { get; set; } = "{}";
        public bool CanRedelegate { get; set; } = false;
        public DateTime? ExpiresAt { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RevokedAt { get; set; }
        
        public virtual AdminHierarchy Delegator { get; set; } = null!;
        public virtual AdminHierarchy Delegate { get; set; } = null!;
        public virtual Permission Permission { get; set; } = null!;
    }
}
