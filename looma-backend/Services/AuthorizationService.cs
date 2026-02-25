using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;
        private readonly IAdminHierarchyService? _adminHierarchyService;

        public AuthorizationService(
            ApplicationDbContext context, 
            IMemoryCache cache,
            IAdminHierarchyService? adminHierarchyService = null)
        {
            _context = context;
            _cache = cache;
            _adminHierarchyService = adminHierarchyService;
        }

        public async Task<bool> HasPermissionAsync(string userId, string permission, string? targetType = null, string? targetId = null)
        {
            // Check if user is an admin with hierarchy
            if (_adminHierarchyService != null)
            {
                var adminHierarchy = await _context.AdminHierarchies
                    .FirstOrDefaultAsync(ah => ah.UserId == userId && ah.IsActive);

                if (adminHierarchy != null)
                {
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
            }

            // Regular permission check
            var userPermissions = await GetUserPermissionsAsync(userId);
            
            // Check for wildcard permissions
            if (userPermissions.Contains("*.*.*")) return true;
            
            // Check exact match
            if (userPermissions.Contains(permission)) return true;
            
            // Check wildcard patterns
            var parts = permission.Split('.');
            if (parts.Length >= 2)
            {
                // Check resource.* (e.g., products.*)
                if (userPermissions.Contains($"{parts[0]}.*")) return true;
                
                // Check resource.action.* (e.g., products.create.*)
                if (parts.Length >= 3 && userPermissions.Contains($"{parts[0]}.{parts[1]}.*")) return true;
            }
            
            return false;
        }

        public async Task<bool> HasAnyPermissionAsync(string userId, params string[] permissions)
        {
            foreach (var permission in permissions)
            {
                if (await HasPermissionAsync(userId, permission))
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> HasAllPermissionsAsync(string userId, params string[] permissions)
        {
            foreach (var permission in permissions)
            {
                if (!await HasPermissionAsync(userId, permission))
                {
                    return false;
                }
            }
            return true;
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
            foreach (var @override in overrides)
            {
                if (@override.IsGranted && !permissions.Contains(@override.Permission.Name))
                {
                    permissions.Add(@override.Permission.Name);
                }
                else if (!@override.IsGranted && permissions.Contains(@override.Permission.Name))
                {
                    permissions.Remove(@override.Permission.Name);
                }
            }

            // Cache for 5 minutes
            _cache.Set(cacheKey, permissions, TimeSpan.FromMinutes(5));

            return permissions;
        }

        public async Task<List<Role>> GetUserRolesAsync(string userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId && (ur.ExpiresAt == null || ur.ExpiresAt > DateTime.UtcNow))
                .Include(ur => ur.Role)
                .Select(ur => ur.Role)
                .ToListAsync();
        }

        public async Task AssignRoleAsync(string userId, int roleId, int? organizationId = null, int? departmentId = null, string? assignedBy = null)
        {
            // Check if role already assigned
            var existing = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId && 
                                          ur.OrganizationId == organizationId && ur.DepartmentId == departmentId);

            if (existing != null)
            {
                return; // Already assigned
            }

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                OrganizationId = organizationId,
                DepartmentId = departmentId,
                AssignedBy = assignedBy,
                AssignedAt = DateTime.UtcNow
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"user_permissions_{userId}");
        }

        public async Task RemoveRoleAsync(string userId, int roleId)
        {
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == userId && ur.RoleId == roleId)
                .ToListAsync();

            _context.UserRoles.RemoveRange(userRoles);
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"user_permissions_{userId}");
        }

        public async Task GrantPermissionAsync(string userId, string permissionName, string grantedBy, string reason, DateTime? expiresAt = null)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName);
            if (permission == null)
            {
                throw new ArgumentException($"Permission '{permissionName}' not found");
            }

            var @override = new PermissionOverride
            {
                UserId = userId,
                PermissionId = permission.Id,
                IsGranted = true,
                Reason = reason,
                GrantedBy = grantedBy,
                GrantedAt = DateTime.UtcNow,
                ExpiresAt = expiresAt
            };

            _context.PermissionOverrides.Add(@override);
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"user_permissions_{userId}");
        }

        public async Task RevokePermissionAsync(string userId, string permissionName, string revokedBy, string reason)
        {
            var permission = await _context.Permissions.FirstOrDefaultAsync(p => p.Name == permissionName);
            if (permission == null)
            {
                throw new ArgumentException($"Permission '{permissionName}' not found");
            }

            var @override = new PermissionOverride
            {
                UserId = userId,
                PermissionId = permission.Id,
                IsGranted = false,
                Reason = reason,
                GrantedBy = revokedBy,
                GrantedAt = DateTime.UtcNow
            };

            _context.PermissionOverrides.Add(@override);
            await _context.SaveChangesAsync();

            // Clear cache
            _cache.Remove($"user_permissions_{userId}");
        }

        private bool MatchesPermission(string userPermission, string requiredPermission)
        {
            if (userPermission == "*.*.*") return true;
            if (userPermission == requiredPermission) return true;

            var userParts = userPermission.Split('.');
            var reqParts = requiredPermission.Split('.');

            // Check resource.*
            if (userParts.Length >= 2 && userParts[1] == "*" && userParts[0] == reqParts[0])
            {
                return true;
            }

            // Check resource.action.*
            if (userParts.Length >= 3 && userParts[2] == "*" && 
                userParts[0] == reqParts[0] && userParts[1] == reqParts[1])
            {
                return true;
            }

            return false;
        }
    }
}
