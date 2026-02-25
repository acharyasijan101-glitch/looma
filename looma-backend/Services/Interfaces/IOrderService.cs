using LoomaBackend.Models;

namespace LoomaBackend.Services.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(string userId, string shippingAddress, string paymentMethod);
        Task<Order?> GetOrderByIdAsync(int orderId, string userId);
        Task<IEnumerable<Order>> GetUserOrdersAsync(string userId);
        Task<Order> UpdateOrderStatusAsync(int orderId, string status);
        Task CancelOrderAsync(int orderId, string userId);
    }
}
