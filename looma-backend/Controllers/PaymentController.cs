using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LoomaBackend.Services.Interfaces;

namespace LoomaBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ICartService _cartService;

        public PaymentController(IPaymentService paymentService, ICartService cartService)
        {
            _paymentService = paymentService;
            _cartService = cartService;
        }

        [HttpPost("create-intent")]
        public async Task<IActionResult> CreatePaymentIntent()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                var total = await _cartService.GetCartTotalAsync(userId);
                var clientSecret = await _paymentService.CreatePaymentIntentAsync(total);
                
                return Ok(new { clientSecret });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmPayment([FromBody] ConfirmPaymentRequest request)
        {
            try
            {
                var success = await _paymentService.ConfirmPaymentAsync(request.PaymentIntentId);
                return Ok(new { success });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("refund")]
        public async Task<IActionResult> CreateRefund([FromBody] RefundRequest request)
        {
            try
            {
                var refundId = await _paymentService.CreateRefundAsync(request.PaymentIntentId, request.Amount);
                return Ok(new { refundId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public record ConfirmPaymentRequest(string PaymentIntentId);
    public record RefundRequest(string PaymentIntentId, decimal? Amount);
}
