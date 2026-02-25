namespace LoomaBackend.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentIntentAsync(decimal amount, string currency = "usd");
        Task<bool> ConfirmPaymentAsync(string paymentIntentId);
        Task<string> CreateRefundAsync(string paymentIntentId, decimal? amount = null);
    }
}
