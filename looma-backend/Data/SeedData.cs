using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using LoomaBackend.Models;

namespace LoomaBackend.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider, UserManager<User> userManager)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            // Check if data already exists
            if (context.Artisans.Any())
            {
                Console.WriteLine("Database already seeded.");
                return; // Database has been seeded
            }

            Console.WriteLine("Seeding database...");

            // Create Super Admin User
            var superAdmin = new User
            {
                UserName = "admin@looma.com",
                Email = "admin@looma.com",
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator"
            };
            var adminResult = await userManager.CreateAsync(superAdmin, "Admin123!");
            if (adminResult.Succeeded)
            {
                Console.WriteLine($"Created Super Admin account: {superAdmin.Email}");
            }

            // Create Producer/Artisan Users
            var producers = new List<(User user, string password, string title, string location, string country)>
            {
                (new User
                {
                    UserName = "maria.santos@looma.com",
                    Email = "maria.santos@looma.com",
                    EmailConfirmed = true,
                    FirstName = "Maria",
                    LastName = "Santos"
                }, "Producer123!", "Master Weaver", "Cusco", "Peru"),

                (new User
                {
                    UserName = "luca.valastro@looma.com",
                    Email = "luca.valastro@looma.com",
                    EmailConfirmed = true,
                    FirstName = "Luca",
                    LastName = "Valastro"
                }, "Producer123!", "Master Potter", "Calabria", "Italy"),

                (new User
                {
                    UserName = "elena.vasquez@looma.com",
                    Email = "elena.vasquez@looma.com",
                    EmailConfirmed = true,
                    FirstName = "Elena",
                    LastName = "Vasquez"
                }, "Producer123!", "Textile Artisan", "Ayacucho", "Peru"),

                (new User
                {
                    UserName = "raj.patel@looma.com",
                    Email = "raj.patel@looma.com",
                    EmailConfirmed = true,
                    FirstName = "Raj",
                    LastName = "Patel"
                }, "Producer123!", "Metal Craftsman", "Jaipur", "India"),

                (new User
                {
                    UserName = "yuki.tanaka@looma.com",
                    Email = "yuki.tanaka@looma.com",
                    EmailConfirmed = true,
                    FirstName = "Yuki",
                    LastName = "Tanaka"
                }, "Producer123!", "Woodwork Master", "Kyoto", "Japan")
            };

            // Create users and artisan profiles
            var artisans = new List<Artisan>();
            for (int i = 0; i < producers.Count; i++)
            {
                var (user, password, title, location, country) = producers[i];
                var result = await userManager.CreateAsync(user, password);
                if (result.Succeeded)
                {
                    Console.WriteLine($"Created producer account: {user.Email}");
                    
                    // Create artisan profile
                    var artisan = new Artisan
                    {
                        UserId = user.Id,
                        Title = title,
                        Location = location,
                        Country = country,
                        HeroImage = $"https://via.placeholder.com/1200x400?text={title.Replace(" ", "+")}",
                        ProfileImage = $"https://via.placeholder.com/400x400?text={user.FirstName}+{user.LastName}",
                        Bio = $"{user.FirstName} {user.LastName} is a {title} from {location}, {country}.",
                        Description = $"Specializing in traditional crafts with years of experience.",
                        Quote = "Crafting tomorrow's heirlooms with ancient techniques.",
                        IsVerified = true
                    };
                    
                    artisans.Add(artisan);
                }
            }

            context.Artisans.AddRange(artisans);
            await context.SaveChangesAsync();

            // Create Sample Products
            var products = new List<Product>
            {
                new Product
                {
                    Name = "Andean Alpaca Wool Throw",
                    Description = "Hand-woven alpaca wool throw using traditional backstrap loom techniques.",
                    Price = 185.00m,
                    Category = "Textiles",
                    Region = "Peru",
                    ArtisanId = artisans[0].Id,
                    StockQuantity = 15,
                    InStock = true,
                    Featured = true
                },

                new Product
                {
                    Name = "Terracotta Clay Vase",
                    Description = "Hand-coiled terracotta vase using 6th generation Italian pottery techniques.",
                    Price = 420.00m,
                    Category = "Ceramics",
                    Region = "Italy",
                    ArtisanId = artisans[1].Id,
                    StockQuantity = 8,
                    InStock = true,
                    Featured = true
                },

                new Product
                {
                    Name = "Indigo Khadi Throw",
                    Description = "Traditional hand-spun natural cotton dyed with organic vegetable indigo.",
                    Price = 120.00m,
                    Category = "Textiles",
                    Region = "Peru",
                    ArtisanId = artisans[2].Id,
                    StockQuantity = 20,
                    InStock = true,
                    Featured = true
                },

                new Product
                {
                    Name = "Brass Tiffin Box",
                    Description = "Traditional polished brass three-tier tiffin lunch box.",
                    Price = 60.00m,
                    Category = "Metalware",
                    Region = "India",
                    ArtisanId = artisans[3].Id,
                    StockQuantity = 25,
                    InStock = true,
                    Featured = false
                },

                new Product
                {
                    Name = "Japanese Wooden Bowl",
                    Description = "Hand-carved wooden bowl with traditional urushi lacquer finish.",
                    Price = 95.00m,
                    Category = "Woodwork",
                    Region = "Japan",
                    ArtisanId = artisans[4].Id,
                    StockQuantity = 12,
                    InStock = true,
                    Featured = true
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();

            // Seed RBAC - Permissions
            await SeedPermissionsAsync(context);

            // Seed RBAC - Roles
            await SeedRolesAsync(context);

            // Assign Super Admin role
            await AssignSuperAdminRoleAsync(context, superAdmin.Id);

            // Create admin hierarchy for Super Admin
            await CreateAdminHierarchyAsync(context, superAdmin.Id);

            // Assign default roles to producers
            await AssignProducerRolesAsync(context, artisans);

            Console.WriteLine("\n=== DATABASE SEEDED SUCCESSFULLY! ===");
            Console.WriteLine("\n=== SUPER ADMIN ACCOUNT ===");
            Console.WriteLine("Email: admin@looma.com | Password: Admin123!");
            Console.WriteLine("(Full system access + impersonation capabilities)");
            Console.WriteLine("\n=== PRODUCER ACCOUNTS ===");
            Console.WriteLine("Email: maria.santos@looma.com | Password: Producer123!");
            Console.WriteLine("Email: luca.valastro@looma.com | Password: Producer123!");
            Console.WriteLine("Email: elena.vasquez@looma.com | Password: Producer123!");
            Console.WriteLine("Email: raj.patel@looma.com | Password: Producer123!");
            Console.WriteLine("Email: yuki.tanaka@looma.com | Password: Producer123!");
            Console.WriteLine("\nYou can now login with any of these accounts!");
        }

        private static async Task SeedPermissionsAsync(ApplicationDbContext context)
        {
            if (context.Permissions.Any()) return;

            Console.WriteLine("Seeding permissions...");

            var permissions = new List<Permission>
            {
                // Product Management
                new Permission { Name = "products.create.own", Resource = "products", Action = "create", Scope = "own", Description = "Create own products", Category = "Product Management" },
                new Permission { Name = "products.create.any", Resource = "products", Action = "create", Scope = "any", Description = "Create any products", Category = "Product Management" },
                new Permission { Name = "products.read.own", Resource = "products", Action = "read", Scope = "own", Description = "View own products", Category = "Product Management" },
                new Permission { Name = "products.read.any", Resource = "products", Action = "read", Scope = "any", Description = "View all products", Category = "Product Management" },
                new Permission { Name = "products.update.own", Resource = "products", Action = "update", Scope = "own", Description = "Edit own products", Category = "Product Management" },
                new Permission { Name = "products.update.any", Resource = "products", Action = "update", Scope = "any", Description = "Edit any products", Category = "Product Management" },
                new Permission { Name = "products.delete.own", Resource = "products", Action = "delete", Scope = "own", Description = "Delete own products", Category = "Product Management" },
                new Permission { Name = "products.delete.any", Resource = "products", Action = "delete", Scope = "any", Description = "Delete any products", Category = "Product Management" },
                new Permission { Name = "products.approve", Resource = "products", Action = "approve", Scope = null, Description = "Approve products", Category = "Product Management" },
                new Permission { Name = "products.feature", Resource = "products", Action = "feature", Scope = null, Description = "Feature products", Category = "Product Management" },

                // Order Management
                new Permission { Name = "orders.view.own", Resource = "orders", Action = "view", Scope = "own", Description = "View own orders", Category = "Order Management" },
                new Permission { Name = "orders.view.any", Resource = "orders", Action = "view", Scope = "any", Description = "View all orders", Category = "Order Management" },
                new Permission { Name = "orders.create", Resource = "orders", Action = "create", Scope = null, Description = "Create orders", Category = "Order Management" },
                new Permission { Name = "orders.update.status", Resource = "orders", Action = "update", Scope = "status", Description = "Update order status", Category = "Order Management" },
                new Permission { Name = "orders.cancel.own", Resource = "orders", Action = "cancel", Scope = "own", Description = "Cancel own orders", Category = "Order Management" },
                new Permission { Name = "orders.cancel.any", Resource = "orders", Action = "cancel", Scope = "any", Description = "Cancel any orders", Category = "Order Management" },
                new Permission { Name = "orders.refund", Resource = "orders", Action = "refund", Scope = null, Description = "Process refunds", Category = "Order Management" },

                // Artisan Management
                new Permission { Name = "artisans.view.own", Resource = "artisans", Action = "view", Scope = "own", Description = "View own profile", Category = "Artisan Management" },
                new Permission { Name = "artisans.view.any", Resource = "artisans", Action = "view", Scope = "any", Description = "View all artisans", Category = "Artisan Management" },
                new Permission { Name = "artisans.update.own", Resource = "artisans", Action = "update", Scope = "own", Description = "Update own profile", Category = "Artisan Management" },
                new Permission { Name = "artisans.update.any", Resource = "artisans", Action = "update", Scope = "any", Description = "Update any artisan", Category = "Artisan Management" },
                new Permission { Name = "artisans.verify", Resource = "artisans", Action = "verify", Scope = null, Description = "Verify artisans", Category = "Artisan Management" },
                new Permission { Name = "artisans.suspend", Resource = "artisans", Action = "suspend", Scope = null, Description = "Suspend artisans", Category = "Artisan Management" },

                // Financial Management
                new Permission { Name = "payouts.request", Resource = "payouts", Action = "request", Scope = null, Description = "Request payout", Category = "Financial Management" },
                new Permission { Name = "payouts.view.own", Resource = "payouts", Action = "view", Scope = "own", Description = "View own payouts", Category = "Financial Management" },
                new Permission { Name = "payouts.view.any", Resource = "payouts", Action = "view", Scope = "any", Description = "View all payouts", Category = "Financial Management" },
                new Permission { Name = "payouts.approve", Resource = "payouts", Action = "approve", Scope = null, Description = "Approve payouts", Category = "Financial Management" },
                new Permission { Name = "payouts.process", Resource = "payouts", Action = "process", Scope = null, Description = "Process payouts", Category = "Financial Management" },

                // Analytics
                new Permission { Name = "analytics.view.own", Resource = "analytics", Action = "view", Scope = "own", Description = "View own analytics", Category = "Analytics" },
                new Permission { Name = "analytics.view.all", Resource = "analytics", Action = "view", Scope = "all", Description = "View all analytics", Category = "Analytics" },

                // User Management
                new Permission { Name = "users.create", Resource = "users", Action = "create", Scope = null, Description = "Create users", Category = "User Management" },
                new Permission { Name = "users.read", Resource = "users", Action = "read", Scope = null, Description = "View users", Category = "User Management" },
                new Permission { Name = "users.update", Resource = "users", Action = "update", Scope = null, Description = "Update users", Category = "User Management" },
                new Permission { Name = "users.delete", Resource = "users", Action = "delete", Scope = null, Description = "Delete users", Category = "User Management" },
                new Permission { Name = "users.assign.roles", Resource = "users", Action = "assign", Scope = "roles", Description = "Assign roles to users", Category = "User Management" },

                // System
                new Permission { Name = "*.*.*", Resource = "*", Action = "*", Scope = "*", Description = "All permissions (Super Admin)", Category = "System" }
            };

            context.Permissions.AddRange(permissions);
            await context.SaveChangesAsync();
            Console.WriteLine($"Seeded {permissions.Count} permissions");
        }

        private static async Task SeedRolesAsync(ApplicationDbContext context)
        {
            if (context.Roles.Any()) return;

            Console.WriteLine("Seeding roles...");

            // Get permissions
            var allPermissions = await context.Permissions.ToListAsync();

            // Super Admin Role
            var superAdminRole = new Role
            {
                Name = "Super Admin",
                Description = "Full system access",
                UserType = "Admin",
                IsSystemRole = true
            };
            context.Roles.Add(superAdminRole);
            await context.SaveChangesAsync();

            var superAdminPerm = allPermissions.First(p => p.Name == "*.*.*");
            context.RolePermissions.Add(new RolePermission { RoleId = superAdminRole.Id, PermissionId = superAdminPerm.Id });

            // Artisan Owner Role
            var artisanOwnerRole = new Role
            {
                Name = "Artisan Owner",
                Description = "Full access to own artisan workspace",
                UserType = "Artisan",
                IsSystemRole = true
            };
            context.Roles.Add(artisanOwnerRole);
            await context.SaveChangesAsync();

            var artisanOwnerPerms = allPermissions.Where(p =>
                p.Name.StartsWith("products.") && p.Scope == "own" ||
                p.Name == "orders.view.own" ||
                p.Name == "orders.update.status" ||
                p.Name == "artisans.view.own" ||
                p.Name == "artisans.update.own" ||
                p.Name == "analytics.view.own" ||
                p.Name == "payouts.request" ||
                p.Name == "payouts.view.own"
            ).ToList();

            foreach (var perm in artisanOwnerPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = artisanOwnerRole.Id, PermissionId = perm.Id });
            }

            // Product Manager Role (for artisan organizations)
            var productManagerRole = new Role
            {
                Name = "Product Manager",
                Description = "Manage products within organization",
                UserType = "Artisan",
                IsSystemRole = true
            };
            context.Roles.Add(productManagerRole);
            await context.SaveChangesAsync();

            var productManagerPerms = allPermissions.Where(p =>
                p.Name.StartsWith("products.") && p.Scope == "own" ||
                p.Name == "orders.view.own"
            ).ToList();

            foreach (var perm in productManagerPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = productManagerRole.Id, PermissionId = perm.Id });
            }

            // Content Manager Role (Admin)
            var contentManagerRole = new Role
            {
                Name = "Content Manager",
                Description = "Manage and moderate content",
                UserType = "Admin",
                IsSystemRole = true
            };
            context.Roles.Add(contentManagerRole);
            await context.SaveChangesAsync();

            var contentManagerPerms = allPermissions.Where(p =>
                p.Name == "products.read.any" ||
                p.Name == "products.approve" ||
                p.Name == "products.feature" ||
                p.Name == "artisans.view.any" ||
                p.Name == "artisans.verify"
            ).ToList();

            foreach (var perm in contentManagerPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = contentManagerRole.Id, PermissionId = perm.Id });
            }

            // Buyer Role
            var buyerRole = new Role
            {
                Name = "Buyer",
                Description = "Standard customer account",
                UserType = "Buyer",
                IsSystemRole = true
            };
            context.Roles.Add(buyerRole);
            await context.SaveChangesAsync();

            var buyerPerms = allPermissions.Where(p =>
                p.Name == "products.read.any" ||
                p.Name == "orders.create" ||
                p.Name == "orders.view.own" ||
                p.Name == "orders.cancel.own" ||
                p.Name == "artisans.view.any"
            ).ToList();

            foreach (var perm in buyerPerms)
            {
                context.RolePermissions.Add(new RolePermission { RoleId = buyerRole.Id, PermissionId = perm.Id });
            }

            await context.SaveChangesAsync();
            Console.WriteLine("Seeded 5 roles with permissions");
        }

        private static async Task AssignProducerRolesAsync(ApplicationDbContext context, List<Artisan> artisans)
        {
            Console.WriteLine("Assigning roles to producers...");

            var artisanOwnerRole = await context.Roles.FirstAsync(r => r.Name == "Artisan Owner");

            foreach (var artisan in artisans)
            {
                // Create organization for artisan
                var organization = new Organization
                {
                    Name = $"{artisan.Title} Workshop",
                    Type = "Individual",
                    OwnerId = artisan.UserId,
                    ArtisanId = artisan.Id,
                    IsActive = true
                };
                context.Organizations.Add(organization);
                await context.SaveChangesAsync();

                // Assign Artisan Owner role
                var userRole = new UserRole
                {
                    UserId = artisan.UserId,
                    RoleId = artisanOwnerRole.Id,
                    OrganizationId = organization.Id,
                    AssignedAt = DateTime.UtcNow
                };
                context.UserRoles.Add(userRole);
            }

            await context.SaveChangesAsync();
            Console.WriteLine($"Assigned Artisan Owner role to {artisans.Count} producers");
        }

        private static async Task AssignSuperAdminRoleAsync(ApplicationDbContext context, string userId)
        {
            Console.WriteLine("Assigning Super Admin role...");

            var superAdminRole = await context.Roles.FirstAsync(r => r.Name == "Super Admin");

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = superAdminRole.Id,
                OrganizationId = null, // Global scope
                AssignedAt = DateTime.UtcNow
            };
            context.UserRoles.Add(userRole);
            await context.SaveChangesAsync();
            Console.WriteLine("Super Admin role assigned");
        }

        private static async Task CreateAdminHierarchyAsync(ApplicationDbContext context, string superAdminUserId)
        {
            Console.WriteLine("Creating admin hierarchy...");

            // Create Super Admin hierarchy (Level 1 - highest)
            var superAdminHierarchy = new AdminHierarchy
            {
                UserId = superAdminUserId,
                ParentAdminId = null,
                Level = 1,
                Title = "Super Administrator",
                ScopeJson = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Type = "global",
                    Value = "*"
                }),
                CanDelegate = true,
                MaxSubordinates = null, // Unlimited
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            context.AdminHierarchies.Add(superAdminHierarchy);
            await context.SaveChangesAsync();

            Console.WriteLine("Admin hierarchy created");
        }
    }
}
