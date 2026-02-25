using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.DTOs;

namespace LoomaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Materials)
                .Include(p => p.Dimensions)
                .Include(p => p.Artisan)
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .Include(p => p.Materials)
                .Include(p => p.Dimensions)
                .Include(p => p.Artisan)
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            return Ok(product);
        }

        [HttpGet("featured")]
        public async Task<ActionResult<IEnumerable<Product>>> GetFeaturedProducts()
        {
            var products = await _context.Products
                .Where(p => p.Featured)
                .Include(p => p.Images)
                .Include(p => p.Artisan)
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("category/{category}")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategory(string category)
        {
            var products = await _context.Products
                .Where(p => p.Category.ToLower() == category.ToLower())
                .Include(p => p.Images)
                .Include(p => p.Artisan)
                .ToListAsync();

            return Ok(products);
        }

        [HttpGet("artisan/{artisanId}")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByArtisan(int artisanId)
        {
            var products = await _context.Products
                .Where(p => p.ArtisanId == artisanId)
                .Include(p => p.Images)
                .ToListAsync();

            return Ok(products);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] CreateProductDTO dto)
        {
            try
            {
                _logger.LogInformation("Creating product with data: {@DTO}", dto);

                // Validate artisan exists
                var artisan = await _context.Artisans.FindAsync(dto.ArtisanId);
                if (artisan == null)
                {
                    _logger.LogWarning("Artisan not found with ID: {ArtisanId}", dto.ArtisanId);
                    return BadRequest(new { message = "Artisan not found" });
                }

                // Create product entity
                var product = new Product
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    Category = dto.Category,
                    Region = dto.Region,
                    ArtisanId = dto.ArtisanId,
                    StockQuantity = dto.StockQuantity,
                    InStock = dto.InStock,
                    Featured = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);

                // Load the artisan for the response
                await _context.Entry(product).Reference(p => p.Artisan).LoadAsync();

                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500, new { message = "An error occurred while creating the product", error = ex.Message });
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDTO dto)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound(new { message = "Product not found" });
                }

                // Update only provided fields
                if (dto.Name != null) product.Name = dto.Name;
                if (dto.Description != null) product.Description = dto.Description;
                if (dto.Price.HasValue) product.Price = dto.Price.Value;
                if (dto.Category != null) product.Category = dto.Category;
                if (dto.Region != null) product.Region = dto.Region;
                if (dto.StockQuantity.HasValue) product.StockQuantity = dto.StockQuantity.Value;
                if (dto.InStock.HasValue) product.InStock = dto.InStock.Value;
                if (dto.Featured.HasValue) product.Featured = dto.Featured.Value;

                product.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating product {ProductId}", id);
                return StatusCode(500, new { message = "An error occurred while updating the product" });
            }
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found" });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<bool> ProductExists(int id)
        {
            return await _context.Products.AnyAsync(e => e.Id == id);
        }
    }
}
