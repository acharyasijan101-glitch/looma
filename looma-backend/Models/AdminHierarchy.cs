using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace LoomaBackend.Models
{
    public class AdminHierarchy
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int? ParentAdminId { get; set; }
        public int Level { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ScopeJson { get; set; } = "{}";
        public bool CanDelegate { get; set; } = false;
        public int? MaxSubordinates { get; set; }
        public bool IsActive { get; set; } = true;
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeactivatedAt { get; set; }
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual AdminHierarchy? ParentAdmin { get; set; }
        public virtual ICollection<AdminHierarchy> Subordinates { get; set; } = new List<AdminHierarchy>();
        public virtual ICollection<AdminScope> Scopes { get; set; } = new List<AdminScope>();
        public virtual ICollection<AdminDelegation> DelegationsGiven { get; set; } = new List<AdminDelegation>();
        public virtual ICollection<AdminDelegation> DelegationsReceived { get; set; } = new List<AdminDelegation>();
        public virtual ICollection<AdminPermissionInheritance> PermissionInheritances { get; set; } = new List<AdminPermissionInheritance>();
        
        // Computed property
        [NotMapped]
        public AdminScopeData Scope
        {
            get => JsonSerializer.Deserialize<AdminScopeData>(ScopeJson) ?? new AdminScopeData();
            set => ScopeJson = JsonSerializer.Serialize(value);
        }
    }

    public class AdminScopeData
    {
        public string Type { get; set; } = "global";
        public string? Value { get; set; }
        public GeographicScope? Geographic { get; set; }
        public string? Department { get; set; }
        public List<string>? Categories { get; set; }
        public List<string>? ArtisanGroups { get; set; }
    }

    public class GeographicScope
    {
        public string? Region { get; set; }
        public string? Country { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? District { get; set; }
    }
}
