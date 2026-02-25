using Microsoft.EntityFrameworkCore;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;

namespace LoomaBackend.Repositories
{
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync()
        {
            return await _dbSet
                .Where(p => p.Featured)
                .Include(p => p.Images)
                .Include(p => p.Artisan)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        {
            return await _dbSet
                .Where(p => p.Category.ToLower() == category.ToLower())
                .Include(p => p.Images)
                .Include(p => p.Artisan)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByArtisanAsync(int artisanId)
        {
            return await _dbSet
                .Where(p => p.ArtisanId == artisanId)
                .Include(p => p.Images)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            return await _dbSet
                .Where(p => p.Name.Contains(searchTerm) || 
                           p.Description.Contains(searchTerm) ||
                           p.Category.Contains(searchTerm))
                .Include(p => p.Images)
                .Include(p => p.Artisan)
                .ToListAsync();
        }

        public async Task<Product?> GetWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Images)
                .Include(p => p.Materials)
                .Include(p => p.Dimensions)
                .Include(p => p.Artisan)
                .Include(p => p.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
