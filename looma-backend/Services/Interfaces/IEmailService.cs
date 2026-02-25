namespace LoomaBackend.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendOrderConfirmationAsync(string email, int orderId);
        Task SendWelcomeEmailAsync(string email, string firstName);
        Task SendPasswordResetAsync(string email, string resetToken);
        Task SendShippingNotificationAsync(string email, int orderId, string trackingNumber);
    }
}
