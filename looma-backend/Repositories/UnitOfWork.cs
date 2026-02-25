using Microsoft.EntityFrameworkCore.Storage;
using LoomaBackend.Data;
using LoomaBackend.Models;
using LoomaBackend.Repositories.Interfaces;

namespace LoomaBackend.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IDbContextTransaction? _transaction;

        public IProductRepository Products { get; }
        public IArtisanRepository Artisans { get; }
        public ICartRepository Carts { get; }
        public IOrderRepository Orders { get; }
        public IRepository<Review> Reviews { get; }
        public IRepository<Wishlist> Wishlists { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Products = new ProductRepository(_context);
            Artisans = new ArtisanRepository(_context);
            Carts = new CartRepository(_context);
            Orders = new OrderRepository(_context);
            Reviews = new Repository<Review>(_context);
            Wishlists = new Repository<Wishlist>(_context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
    }
}
