# 🏢 Multi-Level Admin Hierarchy Architecture

## Overview
Hierarchical admin structure with delegation, permission inheritance, and scope-based access control.

---

## 🎭 Admin Hierarchy Levels

```
Level 0: Super Admin (Platform Owner)
    │
    ├─ Level 1: Global Administrator
    │   │
    │   ├─ Level 2: Regional Administrator (e.g., North America, Europe, Asia)
    │   │   │
    │   │   ├─ Level 3: Country Administrator (e.g., USA, Canada, UK)
    │   │   │   │
    │   │   │   ├─ Level 4: State/Province Administrator
    │   │   │   │   │
    │   │   │   │   ├─ Level 5: City Administrator
    │   │   │   │   │   │
    │   │   │   │   │   └─ Level 6: District Administrator
    │   │   │   │   │
    │   │   │   │   └─ Department Managers (Operations, Finance, etc.)
    │   │   │   │
    │   │   │   └─ Specialized Roles (Content Moderator, Support Lead)
    │   │   │
    │   │   └─ Regional Department Heads
    │   │
    │   └─ Global Department Heads
    │
    └─ Level 1: Platform Administrator (Technical/System)
```

---

## 📊 Enhanced Database Schema

### 1. AdminHierarchy Table
```sql
AdminHierarchy
├── Id (PK)
├── UserId (FK to Users)
├── ParentAdminId (FK to AdminHierarchy) - NULL for top-level
├── Level (0=Super, 1=Global, 2=Regional, etc.)
├── Title (e.g., "Regional Admin - North America")
├── Scope (JSON: geographic, department, category, etc.)
├── CanDelegate (boolean - can create sub-admins)
├── MaxSubordinates (int - limit on direct reports)
├── IsActive (boolean)
├── CreatedBy (FK to Users)
├── CreatedAt (datetime)
├── UpdatedAt (datetime)
└── DeactivatedAt (datetime)
```

### 2. AdminScope Table
```sql
AdminScope
├── Id (PK)
├── AdminHierarchyId (FK)
├── ScopeType (Geographic, Department, Category, Artisan, Product, etc.)
├── ScopeValue (JSON: specific values)
├── InheritToChildren (boolean)
├── CreatedAt (datetime)

Examples:
- Geographic: {"type": "region", "value": "North America"}
- Geographic: {"type": "country", "value": "USA"}
- Geographic: {"type": "state", "value": "California"}
- Department: {"type": "department", "value": "Operations"}
- Category: {"type": "product_category", "value": "Textiles"}
- Artisan: {"type": "artisan_group", "value": "Verified Artisans"}
```

### 3. AdminDelegation Table
```sql
AdminDelegation
├── Id (PK)
├── DelegatorId (FK to AdminHierarchy) - Who delegated
├── DelegateId (FK to AdminHierarchy) - Who received delegation
├── PermissionId (FK to Permissions)
├── Scope (JSON - specific scope for this delegation)
├── CanRedelegate (boolean)
├── ExpiresAt (datetime - optional)
├── Reason (text)
├── CreatedAt (datetime)
└── RevokedAt (datetime)
```

### 4. AdminPermissionInheritance Table
```sql
AdminPermissionInheritance
├── Id (PK)
├── AdminHierarchyId (FK)
├── PermissionId (FK)
├── InheritedFrom (FK to AdminHierarchy) - NULL if directly assigned
├── CanOverride (boolean)
├── IsOverridden (boolean)
├── OverrideValue (boolean - grant/revoke)
└── CreatedAt (datetime)
```

### 5. AdminActivityLog Table
```sql
AdminActivityLog
├── Id (PK)
├── AdminHierarchyId (FK)
├── Action (string - created_user, approved_product, etc.)
├── TargetType (string - User, Product, Artisan, etc.)
├── TargetId (string)
├── Details (JSON)
├── IpAddress (string)
├── UserAgent (string)
├── CreatedAt (datetime)
```

---

## 🔑 Permission Inheritance Rules

### Rule 1: Hierarchical Inheritance
```
Super Admin (Level 0)
    ↓ inherits ALL permissions
Global Admin (Level 1)
    ↓ inherits permissions from parent (with scope restrictions)
Regional Admin (Level 2)
    ↓ inherits permissions from parent (with narrower scope)
Country Admin (Level 3)
    ↓ and so on...
```

### Rule 2: Scope Narrowing
```
Parent Scope: North America
    ↓ Child can only have scope within North America
Child Scope: USA
    ↓ Grandchild can only have scope within USA
Grandchild Scope: California
```

### Rule 3: Permission Delegation
```
Admin A (has permission X with scope Y)
    ↓ can delegate
Admin B (receives permission X with scope Z)
    where Z ⊆ Y (Z must be subset of Y)
```

---

## 🎯 Admin Role Examples

### Level 0: Super Admin
```json
{
  "level": 0,
  "title": "Super Administrator",
  "permissions": ["*.*.*"],
  "scope": {"type": "global", "value": "*"},
  "canDelegate": true,
  "maxSubordinates": null
}
```

### Level 1: Global Administrator
```json
{
  "level": 1,
  "title": "Global Administrator",
  "permissions": [
    "users.*.any",
    "products.*.any",
    "artisans.*.any",
    "orders.*.any",
    "analytics.view.all"
  ],
  "scope": {"type": "global", "value": "*"},
  "canDelegate": true,
  "maxSubordinates": 10
}
```

### Level 2: Regional Administrator (North America)
```json
{
  "level": 2,
  "title": "Regional Administrator - North America",
  "permissions": [
    "users.read.any",
    "users.update.any",
    "products.read.any",
    "products.approve",
    "artisans.read.any",
    "artisans.verify",
    "orders.view.any",
    "analytics.view.regional"
  ],
  "scope": {
    "type": "geographic",
    "region": "North America",
    "countries": ["USA", "Canada", "Mexico"]
  },
  "canDelegate": true,
  "maxSubordinates": 5
}
```

### Level 3: Country Administrator (USA)
```json
{
  "level": 3,
  "title": "Country Administrator - USA",
  "permissions": [
    "users.read.any",
    "products.read.any",
    "products.approve",
    "artisans.read.any",
    "artisans.verify",
    "orders.view.any"
  ],
  "scope": {
    "type": "geographic",
    "country": "USA",
    "states": ["*"]
  },
  "canDelegate": true,
  "maxSubordinates": 10
}
```

### Level 4: State Administrator (California)
```json
{
  "level": 4,
  "title": "State Administrator - California",
  "permissions": [
    "users.read.any",
    "products.read.any",
    "artisans.read.any",
    "artisans.verify",
    "orders.view.any"
  ],
  "scope": {
    "type": "geographic",
    "country": "USA",
    "state": "California",
    "cities": ["*"]
  },
  "canDelegate": true,
  "maxSubordinates": 20
}
```

### Level 5: City Administrator (San Francisco)
```json
{
  "level": 5,
  "title": "City Administrator - San Francisco",
  "permissions": [
    "users.read.any",
    "products.read.any",
    "artisans.read.any",
    "orders.view.any"
  ],
  "scope": {
    "type": "geographic",
    "country": "USA",
    "state": "California",
    "city": "San Francisco"
  },
  "canDelegate": false,
  "maxSubordinates": 5
}
```

### Department-Based Admin (Operations Manager - USA)
```json
{
  "level": 3,
  "title": "Operations Manager - USA",
  "permissions": [
    "orders.view.any",
    "orders.update.status",
    "orders.cancel.any",
    "products.read.any",
    "artisans.read.any"
  ],
  "scope": {
    "type": "department",
    "department": "Operations",
    "geographic": {
      "country": "USA"
    }
  },
  "canDelegate": true,
  "maxSubordinates": 5
}
```

### Category-Based Admin (Textiles Category Manager)
```json
{
  "level": 4,
  "title": "Category Manager - Textiles",
  "permissions": [
    "products.read.any",
    "products.update.any",
    "products.approve",
    "artisans.read.any"
  ],
  "scope": {
    "type": "category",
    "categories": ["Textiles", "Fabrics", "Weaving"]
  },
  "canDelegate": false,
  "maxSubordinates": 3
}
```

---

## 💻 Backend Implementation

### 1. Enhanced Models

```csharp
// Models/AdminHierarchy.cs
public class AdminHierarchy
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int? ParentAdminId { get; set; }
    public int Level { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ScopeJson { get; set; } = "{}"; // JSON for flexible scope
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

// Models/AdminScopeData.cs
public class AdminScopeData
{
    public string Type { get; set; } = "global"; // global, geographic, department, category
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

// Models/AdminScope.cs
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

// Models/AdminDelegation.cs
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
```

### 2. Admin Hierarchy Service

```csharp
// Services/AdminHierarchyService.cs
public interface IAdminHierarchyService
{
    Task<AdminHierarchy> CreateAdminAsync(string userId, int? parentAdminId, string title, AdminScopeData scope, int level);
    Task<bool> CanCreateSubordinateAsync(int adminId);
    Task<List<AdminHierarchy>> GetSubordinatesAsync(int adminId, bool recursive = false);
    Task<List<AdminHierarchy>> GetAdminChainAsync(int adminId); // Get all parents up to root
    Task<bool> IsWithinScopeAsync(int adminId, string targetType, string targetId);
    Task<bool> CanDelegatePermissionAsync(int delegatorId, int delegateId, string permission);
    Task DelegatePermissionAsync(int delegatorId, int delegateId, int permissionId, AdminScopeData scope, bool canRedelegate, DateTime? expiresAt, string reason);
    Task RevokeDelegationAsync(int delegationId, string revokedBy);
    Task<List<Permission>> GetEffectivePermissionsAsync(int adminId);
    Task<AdminScopeData> GetEffectiveScopeAsync(int adminId);
}

public class AdminHierarchyService : IAdminHierarchyService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public AdminHierarchyService(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<AdminHierarchy> CreateAdminAsync(string userId, int? parentAdminId, string title, AdminScopeData scope, int level)
    {
        // Validate parent can create subordinates
        if (parentAdminId.HasValue)
        {
            var canCreate = await CanCreateSubordinateAsync(parentAdminId.Value);
            if (!canCreate)
            {
                throw new InvalidOperationException("Parent admin cannot create more subordinates");
            }

            var parent = await _context.AdminHierarchies.FindAsync(parentAdminId.Value);
            if (parent == null)
            {
                throw new ArgumentException("Parent admin not found");
            }

            // Validate scope is subset of parent scope
            if (!IsScopeSubset(scope, parent.Scope))
            {
                throw new InvalidOperationException("Child scope must be within parent scope");
            }

            // Level must be parent level + 1
            if (level != parent.Level + 1)
            {
                throw new InvalidOperationException("Invalid admin level");
            }
        }

        var admin = new AdminHierarchy
        {
            UserId = userId,
            ParentAdminId = parentAdminId,
            Level = level,
            Title = title,
            Scope = scope,
            CanDelegate = level < 5, // Example: only levels 0-4 can delegate
            MaxSubordinates = level switch
            {
                0 => null, // Super admin - unlimited
                1 => 10,   // Global admin
                2 => 5,    // Regional admin
                3 => 10,   // Country admin
                4 => 20,   // State admin
                _ => 5     // Others
            },
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.AdminHierarchies.Add(admin);
        await _context.SaveChangesAsync();

        // Inherit permissions from parent
        if (parentAdminId.HasValue)
        {
            await InheritPermissionsFromParentAsync(admin.Id, parentAdminId.Value);
        }

        return admin;
    }

    public async Task<bool> CanCreateSubordinateAsync(int adminId)
    {
        var admin = await _context.AdminHierarchies
            .Include(a => a.Subordinates)
            .FirstOrDefaultAsync(a => a.Id == adminId);

        if (admin == null || !admin.CanDelegate || !admin.IsActive)
        {
            return false;
        }

        if (admin.MaxSubordinates.HasValue)
        {
            var activeSubordinates = admin.Subordinates.Count(s => s.IsActive);
            return activeSubordinates < admin.MaxSubordinates.Value;
        }

        return true;
    }

    public async Task<List<AdminHierarchy>> GetAdminChainAsync(int adminId)
    {
        var chain = new List<AdminHierarchy>();
        var current = await _context.AdminHierarchies
            .Include(a => a.ParentAdmin)
            .FirstOrDefaultAsync(a => a.Id == adminId);

        while (current != null)
        {
            chain.Add(current);
            current = current.ParentAdmin;
        }

        chain.Reverse(); // Root first
        return chain;
    }

    public async Task<bool> IsWithinScopeAsync(int adminId, string targetType, string targetId)
    {
        var admin = await _context.AdminHierarchies.FindAsync(adminId);
        if (admin == null) return false;

        var scope = admin.Scope;

        // Super admin has access to everything
        if (admin.Level == 0) return true;

        // Check based on target type
        switch (targetType.ToLower())
        {
            case "product":
                var product = await _context.Products
                    .Include(p => p.Artisan)
                    .FirstOrDefaultAsync(p => p.Id == int.Parse(targetId));
                
                if (product == null) return false;

                // Check geographic scope
                if (scope.Geographic != null)
                {
                    if (!string.IsNullOrEmpty(scope.Geographic.Country) && 
                        product.Artisan.Country != scope.Geographic.Country)
                    {
                        return false;
                    }
                    // Add more geographic checks...
                }

                // Check category scope
                if (scope.Categories != null && scope.Categories.Any())
                {
                    if (!scope.Categories.Contains(product.Category))
                    {
                        return false;
                    }
                }

                return true;

            case "artisan":
                var artisan = await _context.Artisans.FindAsync(int.Parse(targetId));
                if (artisan == null) return false;

                // Check geographic scope
                if (scope.Geographic != null)
                {
                    if (!string.IsNullOrEmpty(scope.Geographic.Country) && 
                        artisan.Country != scope.Geographic.Country)
                    {
                        return false;
                    }
                }

                return true;

            case "order":
                // Similar logic for orders
                return true;

            default:
                return false;
        }
    }

    public async Task<List<Permission>> GetEffectivePermissionsAsync(int adminId)
    {
        var cacheKey = $"admin_permissions_{adminId}";
        
        if (_cache.TryGetValue(cacheKey, out List<Permission>? cached) && cached != null)
        {
            return cached;
        }

        var permissions = new List<Permission>();

        // Get admin chain (all parents)
        var chain = await GetAdminChainAsync(adminId);

        // Collect permissions from all parents (inheritance)
        foreach (var admin in chain)
        {
            var adminPerms = await _context.AdminPermissionInheritances
                .Where(api => api.AdminHierarchyId == admin.Id && !api.IsOverridden)
                .Include(api => api.Permission)
                .Select(api => api.Permission)
                .ToListAsync();

            permissions.AddRange(adminPerms);
        }

        // Get delegated permissions
        var delegated = await _context.AdminDelegations
            .Where(d => d.DelegateId == adminId && 
                       d.RevokedAt == null && 
                       (d.ExpiresAt == null || d.ExpiresAt > DateTime.UtcNow))
            .Include(d => d.Permission)
            .Select(d => d.Permission)
            .ToListAsync();

        permissions.AddRange(delegated);

        // Remove duplicates
        permissions = permissions.DistinctBy(p => p.Id).ToList();

        _cache.Set(cacheKey, permissions, TimeSpan.FromMinutes(5));

        return permissions;
    }

    private bool IsScopeSubset(AdminScopeData childScope, AdminScopeData parentScope)
    {
        // Global parent scope allows any child scope
        if (parentScope.Type == "global") return true;

        // Child must have same or more specific scope type
        if (childScope.Type != parentScope.Type) return false;

        // Geographic scope validation
        if (parentScope.Geographic != null && childScope.Geographic != null)
        {
            var parent = parentScope.Geographic;
            var child = childScope.Geographic;

            // Check region
            if (!string.IsNullOrEmpty(parent.Region) && parent.Region != child.Region)
            {
                return false;
            }

            // Check country
            if (!string.IsNullOrEmpty(parent.Country) && parent.Country != child.Country)
            {
                return false;
            }

            // Check state
            if (!string.IsNullOrEmpty(parent.State) && parent.State != child.State)
            {
                return false;
            }

            // Check city
            if (!string.IsNullOrEmpty(parent.City) && parent.City != child.City)
            {
                return false;
            }
        }

        // Category scope validation
        if (parentScope.Categories != null && childScope.Categories != null)
        {
            // Child categories must be subset of parent categories
            if (!childScope.Categories.All(c => parentScope.Categories.Contains(c)))
            {
                return false;
            }
        }

        return true;
    }

    private async Task InheritPermissionsFromParentAsync(int childAdminId, int parentAdminId)
    {
        var parentPermissions = await _context.AdminPermissionInheritances
            .Where(api => api.AdminHierarchyId == parentAdminId && api.InheritedFrom == null)
            .ToListAsync();

        foreach (var parentPerm in parentPermissions)
        {
            var inheritance = new AdminPermissionInheritance
            {
                AdminHierarchyId = childAdminId,
                PermissionId = parentPerm.PermissionId,
                InheritedFrom = parentAdminId,
                CanOverride = true,
                IsOverridden = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminPermissionInheritances.Add(inheritance);
        }

        await _context.SaveChangesAsync();
    }
}
```

### 3. Enhanced Authorization Service

```csharp
// Update AuthorizationService to check admin hierarchy
public async Task<bool> HasPermissionAsync(string userId, string permission, string? targetType = null, string? targetId = null)
{
    // Check if user is an admin
    var adminHierarchy = await _context.AdminHierarchies
        .FirstOrDefaultAsync(ah => ah.UserId == userId && ah.IsActive);

    if (adminHierarchy != null)
    {
        // Get effective permissions
        var permissions = await _adminHierarchyService.GetEffectivePermissionsAsync(adminHierarchy.Id);
        
        if (!permissions.Any(p => MatchesPermission(p.Name, permission)))
        {
            return false;
        }

        // Check scope if target specified
        if (!string.IsNullOrEmpty(targetType) && !string.IsNullOrEmpty(targetId))
        {
            return await _adminHierarchyService.IsWithinScopeAsync(adminHierarchy.Id, targetType, targetId);
        }

        return true;
    }

    // Fall back to regular permission check
    return await base.HasPermissionAsync(userId, permission);
}
```

### 4. Controller Usage

```csharp
[HttpPut("products/{id}")]
[Authorize]
public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
{
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    // Check permission with scope
    var hasPermission = await _authService.HasPermissionAsync(
        userId, 
        "products.update.any", 
        "product", 
        id.ToString()
    );

    if (!hasPermission)
    {
        return Forbid("You don't have permission to update this product in your scope");
    }

    // Update product
    // ...
}
```

---

## 🎨 Frontend - Admin Hierarchy UI

### Admin Management Dashboard
```typescript
// components/admin-hierarchy/admin-hierarchy.component.ts
export class AdminHierarchyComponent implements OnInit {
  adminTree: AdminNode[] = [];
  selectedAdmin: AdminHierarchy | null = null;

  async loadAdminHierarchy() {
    this.adminTree = await this.http.get<AdminNode[]>('/api/admin/hierarchy').toPromise();
  }

  async createSubordinate(parentId: number) {
    // Show dialog to create subordinate
    // Validate scope is subset of parent
    // Create admin
  }

  async delegatePermission(adminId: number) {
    // Show permission delegation dialog
    // Select permissions to delegate
    // Set scope and expiration
  }

  viewAdminChain(adminId: number) {
    // Show breadcrumb of admin hierarchy
    // Root > Regional > Country > State > City
  }
}
```

---

## 📝 Summary

This multi-level admin architecture provides:

✅ **Unlimited Hierarchy Depth** - Create as many levels as needed  
✅ **Scope Inheritance** - Child admins inherit narrower scopes  
✅ **Permission Delegation** - Admins can delegate to subordinates  
✅ **Geographic Scoping** - Region → Country → State → City  
✅ **Department Scoping** - Department-based admin roles  
✅ **Category Scoping** - Product category-based access  
✅ **Audit Trail** - Track all admin actions  
✅ **Flexible & Scalable** - Add new scope types easily  

Would you like me to implement this complete multi-level admin system?
