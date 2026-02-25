using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;

namespace LoomaBackend.Services
{
    public interface IImpersonationService
    {
        Task<bool> CanImpersonate(string impersonatorId, string targetUserId);
        Task<int> GetAdminLevel(string userId);
        Task<List<string>> GetImpersonatableUserIds(string adminUserId);
    }

    public class ImpersonationService : IImpersonationService
    {
        private readonly ApplicationDbContext _context;

        public ImpersonationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanImpersonate(string impersonatorId, string targetUserId)
        {
            // Same user cannot impersonate themselves
            if (impersonatorId == targetUserId)
                return false;

            // Get impersonator's admin hierarchy
            var impersonatorHierarchy = await _context.AdminHierarchies
                .Include(h => h.User)
                .FirstOrDefaultAsync(h => h.UserId == impersonatorId && h.IsActive);

            // Check if impersonator is Super Admin (can impersonate anyone)
            var impersonatorRoles = await _context.UserRoles
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == impersonatorId)
                .Select(ur => ur.Role.Name)
                .ToListAsync();

            if (impersonatorRoles.Contains("Super Admin"))
                return true;

            // If impersonator has no admin hierarchy, they cannot impersonate
            if (impersonatorHierarchy == null)
                return false;

            // Get target user's admin hierarchy
            var targetHierarchy = await _context.AdminHierarchies
                .FirstOrDefaultAsync(h => h.UserId == targetUserId && h.IsActive);

            // If target has no admin hierarchy (regular user), check if impersonator can delegate
            if (targetHierarchy == null)
            {
                // Admins can impersonate regular users (non-admins)
                return impersonatorHierarchy.CanDelegate;
            }

            // Both are admins - check hierarchy levels
            // Lower level number = higher in hierarchy (Level 1 > Level 2 > Level 3)
            if (impersonatorHierarchy.Level < targetHierarchy.Level)
                return true;

            // Check if target is a subordinate (direct or indirect)
            return await IsSubordinate(impersonatorHierarchy.Id, targetHierarchy.Id);
        }

        public async Task<int> GetAdminLevel(string userId)
        {
            var hierarchy = await _context.AdminHierarchies
                .FirstOrDefaultAsync(h => h.UserId == userId && h.IsActive);

            return hierarchy?.Level ?? int.MaxValue; // Non-admins have the lowest priority
        }

        public async Task<List<string>> GetImpersonatableUserIds(string adminUserId)
        {
            var impersonatableUsers = new List<string>();

            // Check if Super Admin
            var isSuperAdmin = await _context.UserRoles
                .Include(ur => ur.Role)
                .AnyAsync(ur => ur.UserId == adminUserId && ur.Role.Name == "Super Admin");

            if (isSuperAdmin)
            {
                // Super Admin can impersonate everyone except themselves
                impersonatableUsers = await _context.Users
                    .Where(u => u.Id != adminUserId)
                    .Select(u => u.Id)
                    .ToListAsync();
                return impersonatableUsers;
            }

            // Get admin's hierarchy
            var adminHierarchy = await _context.AdminHierarchies
                .FirstOrDefaultAsync(h => h.UserId == adminUserId && h.IsActive);

            if (adminHierarchy == null)
                return impersonatableUsers;

            // Get all subordinates (direct and indirect)
            var subordinateIds = await GetAllSubordinateIds(adminHierarchy.Id);
            
            // Get user IDs from subordinate hierarchies
            var subordinateUserIds = await _context.AdminHierarchies
                .Where(h => subordinateIds.Contains(h.Id))
                .Select(h => h.UserId)
                .ToListAsync();

            impersonatableUsers.AddRange(subordinateUserIds);

            // If admin can delegate, they can also impersonate regular users (non-admins)
            if (adminHierarchy.CanDelegate)
            {
                var regularUserIds = await _context.Users
                    .Where(u => !_context.AdminHierarchies.Any(h => h.UserId == u.Id && h.IsActive))
                    .Where(u => u.Id != adminUserId)
                    .Select(u => u.Id)
                    .ToListAsync();

                impersonatableUsers.AddRange(regularUserIds);
            }

            return impersonatableUsers.Distinct().ToList();
        }

        private async Task<bool> IsSubordinate(int parentId, int targetId)
        {
            var subordinateIds = await GetAllSubordinateIds(parentId);
            return subordinateIds.Contains(targetId);
        }

        private async Task<List<int>> GetAllSubordinateIds(int adminId)
        {
            var subordinates = new List<int>();
            var queue = new Queue<int>();
            queue.Enqueue(adminId);

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();
                var directSubordinates = await _context.AdminHierarchies
                    .Where(h => h.ParentAdminId == currentId && h.IsActive)
                    .Select(h => h.Id)
                    .ToListAsync();

                foreach (var subId in directSubordinates)
                {
                    if (!subordinates.Contains(subId))
                    {
                        subordinates.Add(subId);
                        queue.Enqueue(subId);
                    }
                }
            }

            return subordinates;
        }
    }
}
