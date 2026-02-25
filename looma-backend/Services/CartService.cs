using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Cart> GetUserCartAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetCartWithItemsAsync(userId);
            
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    Items = new List<CartItem>()
                };
                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.SaveChangesAsync();
            }

            return cart;
        }

        public async Task<CartItem> AddToCartAsync(string userId, int productId, int quantity)
        {
            var cart = await GetUserCartAsync(userId);
            var product = await _unitOfWork.Products.GetByIdAsync(productId);

            if (product == null)
                throw new ArgumentException("Product not found");

            var existingItem = cart.Items?.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    Price = product.Price,
                    CreatedAt = DateTime.UtcNow
                };
                cart.Items ??= new List<CartItem>();
                cart.Items.Add(cartItem);
                existingItem = cartItem;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            return existingItem;
        }

        public async Task<CartItem> UpdateCartItemAsync(string userId, int cartItemId, int quantity)
        {
            var cart = await GetUserCartAsync(userId);
            var cartItem = cart.Items?.FirstOrDefault(i => i.Id == cartItemId);

            if (cartItem == null)
                throw new ArgumentException("Cart item not found");

            if (quantity <= 0)
            {
                cart.Items?.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
                cartItem.UpdatedAt = DateTime.UtcNow;
            }

            cart.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();

            return cartItem;
        }

        public async Task RemoveFromCartAsync(string userId, int cartItemId)
        {
            var cart = await GetUserCartAsync(userId);
            var cartItem = cart.Items?.FirstOrDefault(i => i.Id == cartItemId);

            if (cartItem != null)
            {
                cart.Items?.Remove(cartItem);
                cart.UpdatedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task ClearCartAsync(string userId)
        {
            await _unitOfWork.Carts.ClearCartAsync(userId);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<decimal> GetCartTotalAsync(string userId)
        {
            var cart = await GetUserCartAsync(userId);
            return cart.Items?.Sum(i => i.Price * i.Quantity) ?? 0;
        }
    }
}
