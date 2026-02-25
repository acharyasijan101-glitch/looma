using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;

namespace LoomaBackend.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public WishlistController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> GetWishlist()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var wishlist = await _unitOfWork.Wishlists.FindAsync(w => w.UserId == userId);
            return Ok(wishlist);
        }

        [HttpPost]
        public async Task<IActionResult> AddToWishlist([FromBody] AddToWishlistRequest request)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var exists = await _unitOfWork.Wishlists.AnyAsync(w => 
                w.UserId == userId && w.ProductId == request.ProductId);

            if (exists)
                return BadRequest(new { message = "Product already in wishlist" });

            var wishlistItem = new Wishlist
            {
                UserId = userId,
                ProductId = request.ProductId,
                AddedAt = DateTime.UtcNow
            };

            await _unitOfWork.Wishlists.AddAsync(wishlistItem);
            await _unitOfWork.SaveChangesAsync();

            return Ok(wishlistItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromWishlist(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var wishlistItem = await _unitOfWork.Wishlists.GetByIdAsync(id);
            
            if (wishlistItem == null)
                return NotFound(new { message = "Wishlist item not found" });

            if (wishlistItem.UserId != userId)
                return Forbid();

            _unitOfWork.Wishlists.Remove(wishlistItem);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }

    public record AddToWishlistRequest(int ProductId);
}
