using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;

        public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async Task SendOrderConfirmationAsync(string email, int orderId)
        {
            // TODO: Implement with SendGrid/AWS SES
            _logger.LogInformation($"Sending order confirmation to {email} for order {orderId}");
            await Task.CompletedTask;
        }

        public async Task SendWelcomeEmailAsync(string email, string firstName)
        {
            _logger.LogInformation($"Sending welcome email to {email}");
            await Task.CompletedTask;
        }

        public async Task SendPasswordResetAsync(string email, string resetToken)
        {
            _logger.LogInformation($"Sending password reset to {email}");
            await Task.CompletedTask;
        }

        public async Task SendShippingNotificationAsync(string email, int orderId, string trackingNumber)
        {
            _logger.LogInformation($"Sending shipping notification to {email} for order {orderId}");
            await Task.CompletedTask;
        }
    }
}
