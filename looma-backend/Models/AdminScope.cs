namespace LoomaBackend.Models
{
    public class AdminScope
    {
        public int Id { get; set; }
        public int AdminHierarchyId { get; set; }
        public string ScopeType { get; set; } = string.Empty;
        public string ScopeValueJson { get; set; } = "{}";
        public bool InheritToChildren { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public virtual AdminHierarchy AdminHierarchy { get; set; } = null!;
    }
}
