using LoomaBackend.Models;

namespace LoomaBackend.Repositories.Interfaces
{
    public interface IArtisanRepository : IRepository<Artisan>
    {
        Task<Artisan?> GetWithDetailsAsync(int id);
        Task<IEnumerable<Artisan>> GetFeaturedArtisansAsync();
        Task<bool> IsFollowingAsync(int artisanId, string userId);
        Task FollowAsync(int artisanId, string userId);
        Task UnfollowAsync(int artisanId, string userId);
    }
}
