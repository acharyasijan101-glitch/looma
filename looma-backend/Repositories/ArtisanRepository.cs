using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;

namespace LoomaBackend.Repositories
{
    public class ArtisanRepository : Repository<Artisan>, IArtisanRepository
    {
        public ArtisanRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Artisan?> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(a => a.Stats)
                .Include(a => a.Works)
                .Include(a => a.Techniques)
                .Include(a => a.Certifications)
                .Include(a => a.Followers)
                .Include(a => a.Products)
                    .ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Artisan>> GetFeaturedArtisansAsync()
        {
            return await _dbSet
                .Where(a => a.IsVerified)
                .Include(a => a.Stats)
                .Include(a => a.Works)
                .Take(10)
                .ToListAsync();
        }

        public async Task<bool> IsFollowingAsync(int artisanId, string userId)
        {
            return await _context.ArtisanFollowers
                .AnyAsync(af => af.ArtisanId == artisanId && af.UserId == userId);
        }

        public async Task FollowAsync(int artisanId, string userId)
        {
            var follower = new ArtisanFollower
            {
                ArtisanId = artisanId,
                UserId = userId,
                FollowedAt = DateTime.UtcNow
            };
            await _context.ArtisanFollowers.AddAsync(follower);
        }

        public async Task UnfollowAsync(int artisanId, string userId)
        {
            var follower = await _context.ArtisanFollowers
                .FirstOrDefaultAsync(af => af.ArtisanId == artisanId && af.UserId == userId);
            
            if (follower != null)
            {
                _context.ArtisanFollowers.Remove(follower);
            }
        }
    }
}
