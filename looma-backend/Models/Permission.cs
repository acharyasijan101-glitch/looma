namespace LoomaBackend.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // e.g., "products.create.own"
        public string Resource { get; set; } = string.Empty; // products, orders, etc.
        public string Action { get; set; } = string.Empty; // create, read, update, delete
        public string? Scope { get; set; } // own, any, null
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
        public virtual ICollection<PermissionOverride> PermissionOverrides { get; set; } = new List<PermissionOverride>();
    }
}
