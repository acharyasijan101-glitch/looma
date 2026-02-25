using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;
using System.Security.Claims;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArtisansController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ArtisansController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Artisan>>> GetArtisans()
        {
            var artisans = await _context.Artisans
                .Include(a => a.User)
                .Include(a => a.Products)
                .ToListAsync();

            var response = artisans.Select(a => new
            {
                a.Id,
                a.UserId,
                Name = $"{a.User.FirstName} {a.User.LastName}",
                a.Title,
                a.Location,
                a.Country,
                a.ProfileImage,
                a.HeroImage,
                a.Bio,
                a.IsVerified,
                ProductCount = a.Products.Count,
                Specialty = a.Title
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Artisan>> GetArtisan(int id)
        {
            var artisan = await _context.Artisans
                .Include(a => a.User)
                .Include(a => a.Products)
                    .ThenInclude(p => p.Images)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (artisan == null)
            {
                return NotFound(new { message = "Artisan not found" });
            }

            // Create a response object with user name
            var response = new
            {
                artisan.Id,
                artisan.UserId,
                Name = $"{artisan.User.FirstName} {artisan.User.LastName}",
                artisan.Title,
                artisan.Location,
                artisan.Country,
                artisan.HeroImage,
                artisan.ProfileImage,
                artisan.Bio,
                artisan.Description,
                artisan.Quote,
                artisan.IsVerified,
                artisan.CreatedAt,
                Products = artisan.Products.Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.Category,
                    p.Region,
                    Images = p.Images.Select(i => new { i.ImageUrl }).ToList()
                }).ToList(),
                Stats = new List<object>(),
                Works = new List<object>(),
                Techniques = new List<object>(),
                Certifications = new List<object>()
            };

            return Ok(response);
        }

        [HttpGet("{id}/products")]
        public async Task<ActionResult<IEnumerable<Product>>> GetArtisanProducts(int id)
        {
            var products = await _context.Products
                .Where(p => p.ArtisanId == id)
                .Include(p => p.Images)
                .Include(p => p.Materials)
                .ToListAsync();

            return Ok(products);
        }

        [Authorize]
        [HttpPost("{id}/follow")]
        public async Task<IActionResult> FollowArtisan(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var artisan = await _context.Artisans.FindAsync(id);
            if (artisan == null)
            {
                return NotFound(new { message = "Artisan not found" });
            }

            var existingFollow = await _context.ArtisanFollowers
                .FirstOrDefaultAsync(af => af.ArtisanId == id && af.UserId == userId);

            if (existingFollow != null)
            {
                return BadRequest(new { message = "Already following this artisan" });
            }

            var follower = new ArtisanFollower
            {
                ArtisanId = id,
                UserId = userId,
                FollowedAt = DateTime.UtcNow
            };

            _context.ArtisanFollowers.Add(follower);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Successfully followed artisan" });
        }

        [Authorize]
        [HttpDelete("{id}/follow")]
        public async Task<IActionResult> UnfollowArtisan(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var follower = await _context.ArtisanFollowers
                .FirstOrDefaultAsync(af => af.ArtisanId == id && af.UserId == userId);

            if (follower == null)
            {
                return NotFound(new { message = "Not following this artisan" });
            }

            _context.ArtisanFollowers.Remove(follower);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Successfully unfollowed artisan" });
        }

        [Authorize]
        [HttpGet("{id}/is-following")]
        public async Task<ActionResult<bool>> IsFollowing(int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var isFollowing = await _context.ArtisanFollowers
                .AnyAsync(af => af.ArtisanId == id && af.UserId == userId);

            return Ok(new { isFollowing });
        }
    }
}
