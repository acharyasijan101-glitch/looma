using LoomaBackend.Models;

namespace LoomaBackend.Services.Interfaces
{
    public interface ICartService
    {
        Task<Cart> GetUserCartAsync(string userId);
        Task<CartItem> AddToCartAsync(string userId, int productId, int quantity);
        Task<CartItem> UpdateCartItemAsync(string userId, int cartItemId, int quantity);
        Task RemoveFromCartAsync(string userId, int cartItemId);
        Task ClearCartAsync(string userId);
        Task<decimal> GetCartTotalAsync(string userId);
    }
}
