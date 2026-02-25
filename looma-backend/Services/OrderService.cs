using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICartService _cartService;
        private readonly IEmailService _emailService;

        public OrderService(IUnitOfWork unitOfWork, ICartService cartService, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _cartService = cartService;
            _emailService = emailService;
        }

        public async Task<Order> CreateOrderAsync(string userId, string shippingAddress, string paymentMethod)
        {
            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var cart = await _cartService.GetUserCartAsync(userId);

                if (cart.Items == null || !cart.Items.Any())
                    throw new InvalidOperationException("Cart is empty");

                var order = new Order
                {
                    UserId = userId,
                    OrderNumber = GenerateOrderNumber(),
                    OrderDate = DateTime.UtcNow,
                    Status = "Pending",
                    ShippingAddress = shippingAddress,
                    PaymentMethod = paymentMethod,
                    Items = new List<OrderItem>()
                };

                decimal subtotal = 0;
                foreach (var cartItem in cart.Items)
                {
                    var orderItem = new OrderItem
                    {
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.Price,
                        CreatedAt = DateTime.UtcNow
                    };
                    order.Items.Add(orderItem);
                    subtotal += cartItem.Price * cartItem.Quantity;
                }

                order.Subtotal = subtotal;
                order.Tax = subtotal * 0.1m; // 10% tax
                order.ShippingCost = subtotal > 100 ? 0 : 10; // Free shipping over $100
                order.Total = order.Subtotal + order.Tax + order.ShippingCost;

                await _unitOfWork.Orders.AddAsync(order);
                await _cartService.ClearCartAsync(userId);
                await _unitOfWork.CommitTransactionAsync();

                // Send confirmation email (fire and forget)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        var user = await _unitOfWork.Orders.GetOrderWithDetailsAsync(order.Id);
                        if (user?.User?.Email != null)
                        {
                            await _emailService.SendOrderConfirmationAsync(user.User.Email, order.Id);
                        }
                    }
                    catch { /* Log error */ }
                });

                return order;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<Order?> GetOrderByIdAsync(int orderId, string userId)
        {
            var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId);
            
            if (order == null || order.UserId != userId)
                return null;

            return order;
        }

        public async Task<IEnumerable<Order>> GetUserOrdersAsync(string userId)
        {
            return await _unitOfWork.Orders.GetUserOrdersAsync(userId);
        }

        public async Task<Order> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            
            if (order == null)
                throw new ArgumentException("Order not found");

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            if (status == "Shipped")
            {
                order.ShippedDate = DateTime.UtcNow;
            }
            else if (status == "Delivered")
            {
                order.DeliveredDate = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync();
            return order;
        }

        public async Task CancelOrderAsync(int orderId, string userId)
        {
            var order = await _unitOfWork.Orders.GetByIdAsync(orderId);
            
            if (order == null || order.UserId != userId)
                throw new ArgumentException("Order not found");

            if (order.Status != "Pending" && order.Status != "Processing")
                throw new InvalidOperationException("Order cannot be cancelled");

            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
        }

        private string GenerateOrderNumber()
        {
            return $"LM{DateTime.UtcNow:yyyyMMddHHmmss}{new Random().Next(1000, 9999)}";
        }
    }
}
