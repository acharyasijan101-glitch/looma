namespace LoomaBackend.Models
{
    public class AdminPermissionInheritance
    {
        public int Id { get; set; }
        public int AdminHierarchyId { get; set; }
        public int PermissionId { get; set; }
        public int? InheritedFrom { get; set; }
        public bool CanOverride { get; set; } = true;
        public bool IsOverridden { get; set; } = false;
        public bool? OverrideValue { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual AdminHierarchy AdminHierarchy { get; set; } = null!;
        public virtual Permission Permission { get; set; } = null!;
    }
}
