# 🔐 Role-Based Access Control (RBAC) Architecture

## Overview
Dynamic, scalable permission system supporting multiple user types, roles, and granular permissions.

---

## 🎭 User Types & Roles Hierarchy

### 1. System Roles (Top Level)
```
├── Super Admin (Platform Owner)
├── Administrator (Platform Manager)
├── Artisan/Producer (Content Creator)
├── Buyer/Customer (End User)
└── Guest (Unauthenticated)
```

### 2. Administrator Departments
```
Administrator
├── Content Manager
│   ├── Product Moderator
│   ├── Artisan Verifier
│   └── Content Editor
├── Operations Manager
│   ├── Order Manager
│   ├── Shipping Coordinator
│   └── Inventory Manager
├── Finance Manager
│   ├── Payment Processor
│   ├── Payout Manager
│   └── Accountant
├── Marketing Manager
│   ├── Campaign Manager
│   ├── SEO Specialist
│   └── Social Media Manager
└── Support Manager
    ├── Customer Support
    ├── Artisan Support
    └── Technical Support
```

### 3. Artisan/Producer Roles
```
Artisan Organization
├── Owner (Full Access)
├── Manager (Business Operations)
│   ├── Product Manager
│   ├── Inventory Manager
│   └── Marketing Manager
├── Creator (Content Creation)
│   ├── Photographer
│   ├── Content Writer
│   └── Designer
└── Assistant (Limited Access)
    ├── Order Processor
    └── Customer Service
```

---

## 📊 Database Schema

### Tables Structure

#### 1. Users Table (Existing - Enhanced)
```sql
Users
├── Id (PK)
├── Email
├── FirstName
├── LastName
├── UserType (SuperAdmin, Admin, Artisan, Buyer, Guest)
├── IsActive
├── CreatedAt
└── UpdatedAt
```

#### 2. Roles Table
```sql
Roles
├── Id (PK)
├── Name (e.g., "Product Manager", "Content Moderator")
├── Description
├── UserType (Admin, Artisan, etc.)
├── IsSystemRole (true for built-in roles)
├── CreatedAt
└── UpdatedAt
```

#### 3. Permissions Table
```sql
Permissions
├── Id (PK)
├── Name (e.g., "products.create", "orders.view")
├── Resource (products, orders, artisans, etc.)
├── Action (create, read, update, delete, approve, etc.)
├── Description
└── Category (Product Management, Order Management, etc.)
```

#### 4. RolePermissions Table (Many-to-Many)
```sql
RolePermissions
├── Id (PK)
├── RoleId (FK)
├── PermissionId (FK)
└── CreatedAt
```

#### 5. UserRoles Table (Many-to-Many)
```sql
UserRoles
├── Id (PK)
├── UserId (FK)
├── RoleId (FK)
├── OrganizationId (FK) - For artisan organizations
├── DepartmentId (FK) - For admin departments
├── AssignedBy (FK to Users)
├── AssignedAt
└── ExpiresAt (optional)
```

#### 6. Organizations Table (For Artisans)
```sql
Organizations
├── Id (PK)
├── Name
├── Type (Individual, Cooperative, Workshop, etc.)
├── OwnerId (FK to Users)
├── ArtisanId (FK to Artisans)
├── IsActive
├── CreatedAt
└── UpdatedAt
```

#### 7. Departments Table (For Admins)
```sql
Departments
├── Id (PK)
├── Name (Content, Operations, Finance, etc.)
├── Description
├── ParentDepartmentId (FK - for sub-departments)
├── ManagerId (FK to Users)
├── CreatedAt
└── UpdatedAt
```

#### 8. PermissionOverrides Table (User-Specific)
```sql
PermissionOverrides
├── Id (PK)
├── UserId (FK)
├── PermissionId (FK)
├── IsGranted (true = grant, false = revoke)
├── Reason
├── GrantedBy (FK to Users)
├── GrantedAt
└── ExpiresAt (optional)
```

---

## 🔑 Permission Naming Convention

Format: `{resource}.{action}.{scope?}`

### Examples:
```
products.create.own          - Create own products
products.create.any          - Create any products
products.read.own            - View own products
products.read.any            - View all products
products.update.own          - Edit own products
products.update.any          - Edit any products
products.delete.own          - Delete own products
products.delete.any          - Delete any products
products.approve             - Approve products
products.feature             - Feature products

orders.view.own              - View own orders
orders.view.any              - View all orders
orders.update.status         - Update order status
orders.cancel.own            - Cancel own orders
orders.cancel.any            - Cancel any orders

artisans.verify              - Verify artisan profiles
artisans.suspend             - Suspend artisan accounts

payouts.request              - Request payout
payouts.approve              - Approve payouts
payouts.process              - Process payouts

users.create                 - Create users
users.assign.roles           - Assign roles to users
users.manage.permissions     - Manage user permissions

analytics.view.own           - View own analytics
analytics.view.all           - View all analytics

settings.update.own          - Update own settings
settings.update.system       - Update system settings
```

---

## 🎯 Permission Categories

### 1. Product Management
- products.create.own / any
- products.read.own / any
- products.update.own / any
- products.delete.own / any
- products.approve
- products.feature
- products.publish
- products.archive

### 2. Order Management
- orders.view.own / any
- orders.create
- orders.update.status
- orders.cancel.own / any
- orders.refund
- orders.export

### 3. Artisan Management
- artisans.view.own / any
- artisans.update.own / any
- artisans.verify
- artisans.suspend
- artisans.approve

### 4. User Management
- users.create
- users.read
- users.update
- users.delete
- users.assign.roles
- users.manage.permissions

### 5. Financial Management
- payouts.request
- payouts.view.own / any
- payouts.approve
- payouts.process
- payments.view
- payments.refund

### 6. Content Management
- content.create
- content.edit
- content.publish
- content.moderate
- content.delete

### 7. Analytics & Reports
- analytics.view.own
- analytics.view.all
- reports.generate
- reports.export

### 8. System Settings
- settings.view
- settings.update.own
- settings.update.system
- settings.manage.roles
- settings.manage.permissions

---

## 🏢 Predefined Roles & Permissions

### Super Admin
```json
{
  "role": "Super Admin",
  "permissions": ["*.*.*"]  // All permissions
}
```

### Administrator Roles

#### Content Manager
```json
{
  "role": "Content Manager",
  "permissions": [
    "products.read.any",
    "products.approve",
    "products.feature",
    "artisans.read.any",
    "artisans.verify",
    "content.*"
  ]
}
```

#### Operations Manager
```json
{
  "role": "Operations Manager",
  "permissions": [
    "orders.view.any",
    "orders.update.status",
    "orders.cancel.any",
    "products.read.any",
    "artisans.read.any"
  ]
}
```

#### Finance Manager
```json
{
  "role": "Finance Manager",
  "permissions": [
    "payouts.view.any",
    "payouts.approve",
    "payouts.process",
    "payments.view",
    "payments.refund",
    "analytics.view.all"
  ]
}
```

### Artisan Roles

#### Artisan Owner
```json
{
  "role": "Artisan Owner",
  "permissions": [
    "products.*.own",
    "orders.view.own",
    "analytics.view.own",
    "payouts.request",
    "payouts.view.own",
    "users.assign.roles.own",  // Within organization
    "settings.update.own"
  ]
}
```

#### Product Manager (Artisan)
```json
{
  "role": "Product Manager",
  "permissions": [
    "products.create.own",
    "products.read.own",
    "products.update.own",
    "products.delete.own",
    "products.publish.own"
  ]
}
```

#### Content Creator (Artisan)
```json
{
  "role": "Content Creator",
  "permissions": [
    "products.create.own",
    "products.read.own",
    "products.update.own",
    "content.create",
    "content.edit"
  ]
}
```

#### Order Processor (Artisan)
```json
{
  "role": "Order Processor",
  "permissions": [
    "orders.view.own",
    "orders.update.status",
    "products.read.own"
  ]
}
```

### Buyer/Customer
```json
{
  "role": "Buyer",
  "permissions": [
    "products.read.any",
    "orders.create",
    "orders.view.own",
    "orders.cancel.own",
    "artisans.follow",
    "reviews.create"
  ]
}
```

---

## 💻 Backend Implementation

### 1. Models (C#)

```csharp
// Models/Role.cs
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty; // Admin, Artisan, Buyer
    public bool IsSystemRole { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

// Models/Permission.cs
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

// Models/UserRole.cs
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

// Models/Organization.cs
public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // Individual, Cooperative, Workshop
    public string OwnerId { get; set; } = string.Empty;
    public int? ArtisanId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    public virtual User Owner { get; set; } = null!;
    public virtual Artisan? Artisan { get; set; }
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}

// Models/Department.cs
public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? ParentDepartmentId { get; set; }
    public string? ManagerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    public virtual Department? ParentDepartment { get; set; }
    public virtual User? Manager { get; set; }
    public virtual ICollection<Department> SubDepartments { get; set; } = new List<Department>();
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
```

### 2. Authorization Service

```csharp
// Services/AuthorizationService.cs
public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(string userId, string permission);
    Task<bool> HasAnyPermissionAsync(string userId, params string[] permissions);
    Task<bool> HasAllPermissionsAsync(string userId, params string[] permissions);
    Task<List<string>> GetUserPermissionsAsync(string userId);
    Task<List<Role>> GetUserRolesAsync(string userId);
    Task AssignRoleAsync(string userId, int roleId, int? organizationId = null, int? departmentId = null);
    Task RemoveRoleAsync(string userId, int roleId);
    Task GrantPermissionAsync(string userId, string permission, string grantedBy, string reason);
    Task RevokePermissionAsync(string userId, string permission, string revokedBy, string reason);
}

public class AuthorizationService : IAuthorizationService
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public AuthorizationService(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<bool> HasPermissionAsync(string userId, string permission)
    {
        var permissions = await GetUserPermissionsAsync(userId);
        
        // Check for wildcard permissions
        if (permissions.Contains("*.*.*")) return true;
        
        // Check exact match
        if (permissions.Contains(permission)) return true;
        
        // Check wildcard patterns
        var parts = permission.Split('.');
        if (parts.Length >= 2)
        {
            // Check resource.* (e.g., products.*)
            if (permissions.Contains($"{parts[0]}.*")) return true;
            
            // Check resource.action.* (e.g., products.create.*)
            if (parts.Length >= 3 && permissions.Contains($"{parts[0]}.{parts[1]}.*")) return true;
        }
        
        return false;
    }

    public async Task<List<string>> GetUserPermissionsAsync(string userId)
    {
        var cacheKey = $"user_permissions_{userId}";
        
        if (_cache.TryGetValue(cacheKey, out List<string>? cachedPermissions) && cachedPermissions != null)
        {
            return cachedPermissions;
        }

        // Get permissions from roles
        var rolePermissions = await _context.UserRoles
            .Where(ur => ur.UserId == userId && (ur.ExpiresAt == null || ur.ExpiresAt > DateTime.UtcNow))
            .Include(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
            .SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name))
            .Distinct()
            .ToListAsync();

        // Get permission overrides
        var overrides = await _context.PermissionOverrides
            .Where(po => po.UserId == userId && (po.ExpiresAt == null || po.ExpiresAt > DateTime.UtcNow))
            .Include(po => po.Permission)
            .ToListAsync();

        var permissions = rolePermissions.ToList();

        // Apply overrides
        foreach (var override in overrides)
        {
            if (override.IsGranted && !permissions.Contains(override.Permission.Name))
            {
                permissions.Add(override.Permission.Name);
            }
            else if (!override.IsGranted && permissions.Contains(override.Permission.Name))
            {
                permissions.Remove(override.Permission.Name);
            }
        }

        // Cache for 5 minutes
        _cache.Set(cacheKey, permissions, TimeSpan.FromMinutes(5));

        return permissions;
    }

    public async Task AssignRoleAsync(string userId, int roleId, int? organizationId = null, int? departmentId = null)
    {
        var userRole = new UserRole
        {
            UserId = userId,
            RoleId = roleId,
            OrganizationId = organizationId,
            DepartmentId = departmentId,
            AssignedAt = DateTime.UtcNow
        };

        _context.UserRoles.Add(userRole);
        await _context.SaveChangesAsync();

        // Clear cache
        _cache.Remove($"user_permissions_{userId}");
    }
}
```

### 3. Authorization Attribute

```csharp
// Attributes/RequirePermissionAttribute.cs
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class RequirePermissionAttribute : Attribute, IAuthorizationFilter
{
    private readonly string[] _permissions;
    private readonly bool _requireAll;

    public RequirePermissionAttribute(params string[] permissions)
    {
        _permissions = permissions;
        _requireAll = false;
    }

    public RequirePermissionAttribute(bool requireAll, params string[] permissions)
    {
        _permissions = permissions;
        _requireAll = requireAll;
    }

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var authService = context.HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
        var userId = context.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userId))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        bool hasPermission = _requireAll
            ? authService.HasAllPermissionsAsync(userId, _permissions).Result
            : authService.HasAnyPermissionAsync(userId, _permissions).Result;

        if (!hasPermission)
        {
            context.Result = new ForbidResult();
        }
    }
}
```

### 4. Controller Usage

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetProducts()
    {
        // Public endpoint
    }

    [HttpPost]
    [RequirePermission("products.create.own", "products.create.any")]
    public async Task<IActionResult> CreateProduct([FromBody] Product product)
    {
        // Only users with create permission can access
    }

    [HttpPut("{id}")]
    [RequirePermission("products.update.own", "products.update.any")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] Product product)
    {
        // Check if user owns the product for .own permission
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var existingProduct = await _context.Products.FindAsync(id);
        
        var hasAnyPermission = await _authService.HasPermissionAsync(userId, "products.update.any");
        var hasOwnPermission = await _authService.HasPermissionAsync(userId, "products.update.own");
        
        if (!hasAnyPermission && hasOwnPermission && existingProduct.Artisan.UserId != userId)
        {
            return Forbid();
        }
        
        // Update product
    }

    [HttpDelete("{id}")]
    [RequirePermission("products.delete.own", "products.delete.any")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        // Similar ownership check
    }

    [HttpPost("{id}/approve")]
    [RequirePermission("products.approve")]
    public async Task<IActionResult> ApproveProduct(int id)
    {
        // Only admins with approve permission
    }
}
```

---

## 🎨 Frontend Implementation

### 1. Permission Service (Angular)

```typescript
// services/permission.service.ts
@Injectable({
  providedIn: 'root'
})
export class PermissionService {
  private permissions: string[] = [];
  private roles: any[] = [];

  constructor(private http: HttpClient) {}

  async loadPermissions(): Promise<void> {
    const response = await this.http.get<any>('/api/auth/permissions').toPromise();
    this.permissions = response.permissions;
    this.roles = response.roles;
  }

  hasPermission(permission: string): boolean {
    // Check wildcard
    if (this.permissions.includes('*.*.*')) return true;
    
    // Check exact match
    if (this.permissions.includes(permission)) return true;
    
    // Check patterns
    const parts = permission.split('.');
    if (parts.length >= 2) {
      if (this.permissions.includes(`${parts[0]}.*`)) return true;
      if (parts.length >= 3 && this.permissions.includes(`${parts[0]}.${parts[1]}.*`)) return true;
    }
    
    return false;
  }

  hasAnyPermission(...permissions: string[]): boolean {
    return permissions.some(p => this.hasPermission(p));
  }

  hasAllPermissions(...permissions: string[]): boolean {
    return permissions.every(p => this.hasPermission(p));
  }

  hasRole(roleName: string): boolean {
    return this.roles.some(r => r.name === roleName);
  }

  getUserType(): string {
    // Return: SuperAdmin, Admin, Artisan, Buyer
    return this.roles[0]?.userType || 'Guest';
  }
}
```

### 2. Permission Directive

```typescript
// directives/has-permission.directive.ts
@Directive({
  selector: '[hasPermission]',
  standalone: true
})
export class HasPermissionDirective implements OnInit {
  @Input() hasPermission!: string | string[];
  @Input() requireAll: boolean = false;

  constructor(
    private templateRef: TemplateRef<any>,
    private viewContainer: ViewContainerRef,
    private permissionService: PermissionService
  ) {}

  ngOnInit() {
    this.updateView();
  }

  private updateView() {
    const permissions = Array.isArray(this.hasPermission) 
      ? this.hasPermission 
      : [this.hasPermission];

    const hasPermission = this.requireAll
      ? this.permissionService.hasAllPermissions(...permissions)
      : this.permissionService.hasAnyPermission(...permissions);

    if (hasPermission) {
      this.viewContainer.createEmbeddedView(this.templateRef);
    } else {
      this.viewContainer.clear();
    }
  }
}
```

### 3. Route Guard

```typescript
// guards/permission.guard.ts
@Injectable({
  providedIn: 'root'
})
export class PermissionGuard implements CanActivate {
  constructor(
    private permissionService: PermissionService,
    private router: Router
  ) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    const requiredPermissions = route.data['permissions'] as string[];
    const requireAll = route.data['requireAll'] as boolean || false;

    if (!requiredPermissions) return true;

    const hasPermission = requireAll
      ? this.permissionService.hasAllPermissions(...requiredPermissions)
      : this.permissionService.hasAnyPermission(...requiredPermissions);

    if (!hasPermission) {
      this.router.navigate(['/unauthorized']);
      return false;
    }

    return true;
  }
}
```

### 4. Usage in Components

```typescript
// In template
<button *hasPermission="'products.create.own'" (click)="createProduct()">
  Create Product
</button>

<button *hasPermission="['products.update.own', 'products.update.any']" (click)="editProduct()">
  Edit Product
</button>

<div *hasPermission="'products.approve'">
  <button (click)="approveProduct()">Approve</button>
</div>

// In routes
const routes: Routes = [
  {
    path: 'artisan/dashboard',
    component: ArtisanDashboardComponent,
    canActivate: [PermissionGuard],
    data: { permissions: ['analytics.view.own'] }
  },
  {
    path: 'admin/products',
    component: AdminProductsComponent,
    canActivate: [PermissionGuard],
    data: { permissions: ['products.read.any'] }
  }
];

// In component code
if (this.permissionService.hasPermission('products.delete.own')) {
  // Show delete button
}
```

---

## 🚀 Implementation Steps

### Phase 1: Database & Models
1. Create migration for new tables
2. Add models (Role, Permission, UserRole, etc.)
3. Seed default roles and permissions

### Phase 2: Backend Services
1. Implement AuthorizationService
2. Create RequirePermission attribute
3. Update controllers with permission checks

### Phase 3: Frontend Services
1. Create PermissionService
2. Create HasPermission directive
3. Create PermissionGuard

### Phase 4: UI Implementation
1. Admin panel for role management
2. Permission assignment UI
3. User role management
4. Department/Organization management

---

## 📝 Next Steps

Would you like me to:
1. ✅ Implement the complete RBAC system (database + backend + frontend)?
2. ✅ Create admin panels for managing roles and permissions?
3. ✅ Build the artisan workspace with proper role-based access?
4. ✅ Add department management for administrators?

This architecture is:
- ✅ Scalable (add new roles/permissions easily)
- ✅ Flexible (per-user overrides)
- ✅ Hierarchical (organizations, departments)
- ✅ Cached (performance optimized)
- ✅ Auditable (track who assigned what)
- ✅ Time-bound (expiring permissions)

Let me know which part you'd like me to implement first!
