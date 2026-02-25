using LoomaBackend.Models;

namespace LoomaBackend.Repositories.Interfaces
{
    public interface ICartRepository : IRepository<Cart>
    {
        Task<Cart?> GetUserCartAsync(string userId);
        Task<Cart?> GetCartWithItemsAsync(string userId);
        Task ClearCartAsync(string userId);
    }
}
