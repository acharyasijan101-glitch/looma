using LoomaBackend.Models;

namespace LoomaBackend.Services.Interfaces
{
    public interface IAdminHierarchyService
    {
        Task<AdminHierarchy> CreateAdminAsync(string userId, int? parentAdminId, string title, AdminScopeData scope, int level);
        Task<bool> CanCreateSubordinateAsync(int adminId);
        Task<List<AdminHierarchy>> GetSubordinatesAsync(int adminId, bool recursive = false);
        Task<List<AdminHierarchy>> GetAdminChainAsync(int adminId);
        Task<bool> IsWithinScopeAsync(int adminId, string targetType, string targetId);
        Task<bool> CanDelegatePermissionAsync(int delegatorId, int delegateId, string permission);
        Task DelegatePermissionAsync(int delegatorId, int delegateId, int permissionId, AdminScopeData scope, bool canRedelegate, DateTime? expiresAt, string reason);
        Task RevokeDelegationAsync(int delegationId, string revokedBy);
        Task<List<Permission>> GetEffectivePermissionsAsync(int adminId);
        Task<AdminScopeData> GetEffectiveScopeAsync(int adminId);
    }
}
