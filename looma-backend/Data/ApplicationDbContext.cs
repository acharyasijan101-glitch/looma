using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Models;

namespace LoomaBackend.Data
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Artisan> Artisans { get; set; }
        public DbSet<ArtisanStat> ArtisanStats { get; set; }
        public DbSet<ArtisanWork> ArtisanWorks { get; set; }
        public DbSet<ArtisanTechnique> ArtisanTechniques { get; set; }
        public DbSet<ArtisanCertification> ArtisanCertifications { get; set; }
        public DbSet<ArtisanFollower> ArtisanFollowers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductMaterial> ProductMaterials { get; set; }
        public DbSet<ProductDimension> ProductDimensions { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Review> Reviews { get; set; }
        
        // RBAC Tables
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<PermissionOverride> PermissionOverrides { get; set; }
        public DbSet<AdminHierarchy> AdminHierarchies { get; set; }
        public DbSet<AdminScope> AdminScopes { get; set; }
        public DbSet<AdminDelegation> AdminDelegations { get; set; }
        public DbSet<AdminPermissionInheritance> AdminPermissionInheritances { get; set; }
        public DbSet<AdminActivityLog> AdminActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User - Artisan (One-to-One)
            builder.Entity<User>()
                .HasOne(u => u.ArtisanProfile)
                .WithOne(a => a.User)
                .HasForeignKey<Artisan>(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Artisan - Product (One-to-Many)
            builder.Entity<Artisan>()
                .HasMany(a => a.Products)
                .WithOne(p => p.Artisan)
                .HasForeignKey(p => p.ArtisanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product - ProductImage (One-to-Many)
            builder.Entity<Product>()
                .HasMany(p => p.Images)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - ProductDimension (One-to-One)
            builder.Entity<Product>()
                .HasOne(p => p.Dimensions)
                .WithOne(pd => pd.Product)
                .HasForeignKey<ProductDimension>(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Order (One-to-Many)
            builder.Entity<User>()
                .HasMany(u => u.Orders)
                .WithOne(o => o.User)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order - OrderItem (One-to-Many)
            builder.Entity<Order>()
                .HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Cart (One-to-One)
            builder.Entity<User>()
                .HasOne(u => u.Cart)
                .WithOne(c => c.User)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Cart - CartItem (One-to-Many)
            builder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Wishlist (One-to-Many)
            builder.Entity<User>()
                .HasMany(u => u.Wishlists)
                .WithOne(w => w.User)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - Review (One-to-Many)
            builder.Entity<User>()
                .HasMany(u => u.Reviews)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product - Review (One-to-Many)
            builder.Entity<Product>()
                .HasMany(p => p.Reviews)
                .WithOne(r => r.Product)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Artisan - ArtisanFollower (One-to-Many)
            builder.Entity<Artisan>()
                .HasMany(a => a.Followers)
                .WithOne(af => af.Artisan)
                .HasForeignKey(af => af.ArtisanId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - ArtisanFollower (One-to-Many)
            builder.Entity<User>()
                .HasMany(u => u.FollowedArtisans)
                .WithOne(af => af.User)
                .HasForeignKey(af => af.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Decimal precision for prices
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.Subtotal)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.Tax)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.ShippingCost)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.Total)
                .HasPrecision(18, 2);

            builder.Entity<OrderItem>()
                .Property(oi => oi.Price)
                .HasPrecision(18, 2);

            builder.Entity<CartItem>()
                .Property(ci => ci.Price)
                .HasPrecision(18, 2);

            // Indexes for performance
            builder.Entity<Product>()
                .HasIndex(p => p.Category);

            builder.Entity<Product>()
                .HasIndex(p => p.Featured);

            builder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(o => o.Status);

            // RBAC Relationships
            
            // Role - RolePermission (One-to-Many)
            builder.Entity<Role>()
                .HasMany(r => r.RolePermissions)
                .WithOne(rp => rp.Role)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Permission - RolePermission (One-to-Many)
            builder.Entity<Permission>()
                .HasMany(p => p.RolePermissions)
                .WithOne(rp => rp.Permission)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // User - UserRole (One-to-Many)
            builder.Entity<User>()
                .HasMany<UserRole>()
                .WithOne(ur => ur.User)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Role - UserRole (One-to-Many)
            builder.Entity<Role>()
                .HasMany(r => r.UserRoles)
                .WithOne(ur => ur.Role)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Organization - UserRole (One-to-Many)
            builder.Entity<Organization>()
                .HasMany(o => o.UserRoles)
                .WithOne(ur => ur.Organization)
                .HasForeignKey(ur => ur.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department - UserRole (One-to-Many)
            builder.Entity<Department>()
                .HasMany(d => d.UserRoles)
                .WithOne(ur => ur.Department)
                .HasForeignKey(ur => ur.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Organization (One-to-Many as Owner)
            builder.Entity<User>()
                .HasMany<Organization>()
                .WithOne(o => o.Owner)
                .HasForeignKey(o => o.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Artisan - Organization (One-to-One)
            builder.Entity<Artisan>()
                .HasOne<Organization>()
                .WithOne(o => o.Artisan)
                .HasForeignKey<Organization>(o => o.ArtisanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Department - ParentDepartment (Self-referencing)
            builder.Entity<Department>()
                .HasOne(d => d.ParentDepartment)
                .WithMany(d => d.SubDepartments)
                .HasForeignKey(d => d.ParentDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // User - PermissionOverride (One-to-Many)
            builder.Entity<User>()
                .HasMany<PermissionOverride>()
                .WithOne(po => po.User)
                .HasForeignKey(po => po.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Permission - PermissionOverride (One-to-Many)
            builder.Entity<Permission>()
                .HasMany(p => p.PermissionOverrides)
                .WithOne(po => po.Permission)
                .HasForeignKey(po => po.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // AdminHierarchy - User (Many-to-One)
            builder.Entity<AdminHierarchy>()
                .HasOne(ah => ah.User)
                .WithMany()
                .HasForeignKey(ah => ah.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminHierarchy - ParentAdmin (Self-referencing)
            builder.Entity<AdminHierarchy>()
                .HasOne(ah => ah.ParentAdmin)
                .WithMany(ah => ah.Subordinates)
                .HasForeignKey(ah => ah.ParentAdminId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminHierarchy - AdminScope (One-to-Many)
            builder.Entity<AdminHierarchy>()
                .HasMany(ah => ah.Scopes)
                .WithOne(asc => asc.AdminHierarchy)
                .HasForeignKey(asc => asc.AdminHierarchyId)
                .OnDelete(DeleteBehavior.Cascade);

            // AdminDelegation - Delegator (Many-to-One)
            builder.Entity<AdminDelegation>()
                .HasOne(ad => ad.Delegator)
                .WithMany(ah => ah.DelegationsGiven)
                .HasForeignKey(ad => ad.DelegatorId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminDelegation - Delegate (Many-to-One)
            builder.Entity<AdminDelegation>()
                .HasOne(ad => ad.Delegate)
                .WithMany(ah => ah.DelegationsReceived)
                .HasForeignKey(ad => ad.DelegateId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminDelegation - Permission (Many-to-One)
            builder.Entity<AdminDelegation>()
                .HasOne(ad => ad.Permission)
                .WithMany()
                .HasForeignKey(ad => ad.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminPermissionInheritance - AdminHierarchy (Many-to-One)
            builder.Entity<AdminPermissionInheritance>()
                .HasOne(api => api.AdminHierarchy)
                .WithMany(ah => ah.PermissionInheritances)
                .HasForeignKey(api => api.AdminHierarchyId)
                .OnDelete(DeleteBehavior.Cascade);

            // AdminPermissionInheritance - Permission (Many-to-One)
            builder.Entity<AdminPermissionInheritance>()
                .HasOne(api => api.Permission)
                .WithMany()
                .HasForeignKey(api => api.PermissionId)
                .OnDelete(DeleteBehavior.Restrict);

            // AdminActivityLog - AdminHierarchy (Many-to-One)
            builder.Entity<AdminActivityLog>()
                .HasOne(aal => aal.AdminHierarchy)
                .WithMany()
                .HasForeignKey(aal => aal.AdminHierarchyId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes for RBAC
            builder.Entity<Permission>()
                .HasIndex(p => p.Name)
                .IsUnique();

            builder.Entity<Role>()
                .HasIndex(r => r.Name);

            builder.Entity<UserRole>()
                .HasIndex(ur => ur.UserId);

            builder.Entity<AdminHierarchy>()
                .HasIndex(ah => ah.UserId);

            builder.Entity<AdminHierarchy>()
                .HasIndex(ah => ah.Level);
        }
    }
}
