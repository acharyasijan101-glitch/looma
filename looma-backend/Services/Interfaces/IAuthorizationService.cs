using LoomaBackend.Models;

namespace LoomaBackend.Services.Interfaces
{
    public interface IAuthorizationService
    {
        Task<bool> HasPermissionAsync(string userId, string permission, string? targetType = null, string? targetId = null);
        Task<bool> HasAnyPermissionAsync(string userId, params string[] permissions);
        Task<bool> HasAllPermissionsAsync(string userId, params string[] permissions);
        Task<List<string>> GetUserPermissionsAsync(string userId);
        Task<List<Role>> GetUserRolesAsync(string userId);
        Task AssignRoleAsync(string userId, int roleId, int? organizationId = null, int? departmentId = null, string? assignedBy = null);
        Task RemoveRoleAsync(string userId, int roleId);
        Task GrantPermissionAsync(string userId, string permission, string grantedBy, string reason, DateTime? expiresAt = null);
        Task RevokePermissionAsync(string userId, string permission, string revokedBy, string reason);
    }
}
