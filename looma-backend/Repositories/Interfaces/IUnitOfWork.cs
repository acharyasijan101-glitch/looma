using LoomaBackend.Models;

namespace LoomaBackend.Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IArtisanRepository Artisans { get; }
        ICartRepository Carts { get; }
        IOrderRepository Orders { get; }
        IRepository<Review> Reviews { get; }
        IRepository<Wishlist> Wishlists { get; }
        
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
