namespace LoomaBackend.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public int ArtisanId { get; set; }
        public bool InStock { get; set; } = true;
        public bool Featured { get; set; } = false;
        public int StockQuantity { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Artisan Artisan { get; set; } = null!;
        public virtual ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public virtual ICollection<ProductMaterial> Materials { get; set; } = new List<ProductMaterial>();
        public virtual ProductDimension? Dimensions { get; set; }
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<Wishlist> Wishlists { get; set; } = new List<Wishlist>();
    }

    public class ProductImage
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public int Order { get; set; } = 0;
        
        public virtual Product Product { get; set; } = null!;
    }

    public class ProductMaterial
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        
        public virtual Product Product { get; set; } = null!;
    }

    public class ProductDimension
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string? Height { get; set; }
        public string? Width { get; set; }
        public string? Depth { get; set; }
        public string? Weight { get; set; }
        
        public virtual Product Product { get; set; } = null!;
    }
}
