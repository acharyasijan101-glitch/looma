using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Services
{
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
                CanDelegate = level < 5,
                MaxSubordinates = level switch
                {
                    0 => null,
                    1 => 10,
                    2 => 5,
                    3 => 10,
                    4 => 20,
                    _ => 5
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

        public async Task<List<AdminHierarchy>> GetSubordinatesAsync(int adminId, bool recursive = false)
        {
            if (!recursive)
            {
                return await _context.AdminHierarchies
                    .Where(ah => ah.ParentAdminId == adminId)
                    .ToListAsync();
            }

            var subordinates = new List<AdminHierarchy>();
            await GetSubordinatesRecursiveAsync(adminId, subordinates);
            return subordinates;
        }

        private async Task GetSubordinatesRecursiveAsync(int adminId, List<AdminHierarchy> result)
        {
            var direct = await _context.AdminHierarchies
                .Where(ah => ah.ParentAdminId == adminId)
                .ToListAsync();

            result.AddRange(direct);

            foreach (var subordinate in direct)
            {
                await GetSubordinatesRecursiveAsync(subordinate.Id, result);
            }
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
                if (current.ParentAdminId.HasValue)
                {
                    current = await _context.AdminHierarchies
                        .Include(a => a.ParentAdmin)
                        .FirstOrDefaultAsync(a => a.Id == current.ParentAdminId.Value);
                }
                else
                {
                    current = null;
                }
            }

            chain.Reverse();
            return chain;
        }

        public async Task<bool> IsWithinScopeAsync(int adminId, string targetType, string targetId)
        {
            var admin = await _context.AdminHierarchies.FindAsync(adminId);
            if (admin == null) return false;

            var scope = admin.Scope;

            // Super admin has access to everything
            if (admin.Level == 0) return true;

            // Global scope has access to everything
            if (scope.Type == "global") return true;

            switch (targetType.ToLower())
            {
                case "product":
                    var product = await _context.Products
                        .Include(p => p.Artisan)
                        .FirstOrDefaultAsync(p => p.Id == int.Parse(targetId));
                    
                    if (product == null) return false;

                    if (scope.Geographic != null)
                    {
                        if (!string.IsNullOrEmpty(scope.Geographic.Country) && 
                            product.Artisan.Country != scope.Geographic.Country)
                        {
                            return false;
                        }
                    }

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
                    return true;

                default:
                    return false;
            }
        }

        public async Task<bool> CanDelegatePermissionAsync(int delegatorId, int delegateId, string permission)
        {
            var delegator = await _context.AdminHierarchies.FindAsync(delegatorId);
            if (delegator == null || !delegator.CanDelegate) return false;

            var @delegate = await _context.AdminHierarchies.FindAsync(delegateId);
            if (@delegate == null) return false;

            // Check if delegate is subordinate
            var chain = await GetAdminChainAsync(delegateId);
            if (!chain.Any(a => a.Id == delegatorId)) return false;

            // Check if delegator has the permission
            var permissions = await GetEffectivePermissionsAsync(delegatorId);
            return permissions.Any(p => p.Name == permission);
        }

        public async Task DelegatePermissionAsync(int delegatorId, int delegateId, int permissionId, AdminScopeData scope, bool canRedelegate, DateTime? expiresAt, string reason)
        {
            var delegation = new AdminDelegation
            {
                DelegatorId = delegatorId,
                DelegateId = delegateId,
                PermissionId = permissionId,
                ScopeJson = System.Text.Json.JsonSerializer.Serialize(scope),
                CanRedelegate = canRedelegate,
                ExpiresAt = expiresAt,
                Reason = reason,
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminDelegations.Add(delegation);
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"admin_permissions_{delegateId}");
        }

        public async Task RevokeDelegationAsync(int delegationId, string revokedBy)
        {
            var delegation = await _context.AdminDelegations.FindAsync(delegationId);
            if (delegation == null) return;

            delegation.RevokedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"admin_permissions_{delegation.DelegateId}");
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

        public async Task<AdminScopeData> GetEffectiveScopeAsync(int adminId)
        {
            var admin = await _context.AdminHierarchies.FindAsync(adminId);
            return admin?.Scope ?? new AdminScopeData();
        }

        private bool IsScopeSubset(AdminScopeData childScope, AdminScopeData parentScope)
        {
            if (parentScope.Type == "global") return true;
            if (childScope.Type != parentScope.Type) return false;

            if (parentScope.Geographic != null && childScope.Geographic != null)
            {
                var parent = parentScope.Geographic;
                var child = childScope.Geographic;

                if (!string.IsNullOrEmpty(parent.Region) && parent.Region != child.Region)
                    return false;

                if (!string.IsNullOrEmpty(parent.Country) && parent.Country != child.Country)
                    return false;

                if (!string.IsNullOrEmpty(parent.State) && parent.State != child.State)
                    return false;

                if (!string.IsNullOrEmpty(parent.City) && parent.City != child.City)
                    return false;
            }

            if (parentScope.Categories != null && childScope.Categories != null)
            {
                if (!childScope.Categories.All(c => parentScope.Categories.Contains(c)))
                    return false;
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
}
