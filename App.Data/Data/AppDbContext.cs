using App.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Data.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserEntity>()
            .HasOne(u => u.Role)
            .WithMany()
            .HasForeignKey(u => u.RoleId);

        modelBuilder.Entity<ProductEntity>()
            .HasOne(p => p.Seller)
            .WithMany()
            .HasForeignKey(p => p.SellerId);

        modelBuilder.Entity<ProductEntity>()
            .HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId);

        // Product -> ProductImage
        modelBuilder.Entity<ProductImageEntity>()
            .HasOne(pi => pi.Product)
            .WithMany()
            .HasForeignKey(pi => pi.ProductId);

        // Product -> ProductComment
        modelBuilder.Entity<ProductCommentEntity>()
            .HasOne(pc => pc.Product)
            .WithMany()
            .HasForeignKey(pc => pc.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        // User -> ProductComment
        modelBuilder.Entity<ProductCommentEntity>()
            .HasOne(pc => pc.User)
            .WithMany()
            .HasForeignKey(pc => pc.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // User -> CartItem
        modelBuilder.Entity<CartItemEntity>()
            .HasOne(ci => ci.User)
            .WithMany()
            .HasForeignKey(ci => ci.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // Product -> CartItem
        modelBuilder.Entity<CartItemEntity>()
            .HasOne(ci => ci.Product)
            .WithMany()
            .HasForeignKey(ci => ci.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        // User -> Order
        modelBuilder.Entity<OrderEntity>()
            .HasOne(o => o.User)
            .WithMany()
            .HasForeignKey(o => o.UserId);

        // Order -> OrderItem
        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.Order)
            .WithMany()
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.NoAction);

        // Product -> OrderItem
        modelBuilder.Entity<OrderItemEntity>()
            .HasOne(oi => oi.Product)
            .WithMany()
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.NoAction);


        // User -> PasswordResetToken
        modelBuilder.Entity<PasswordResetTokenEntity>()
            .HasOne(t => t.User)
            .WithMany()
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        // TokenHash benzersiz olmalıdır
        modelBuilder.Entity<PasswordResetTokenEntity>()
            .HasIndex(t => t.TokenHash)
            .IsUnique();


        // Default Values
        modelBuilder.Entity<UserEntity>()
            .Property(u => u.Enabled)
            .HasDefaultValue(true);

        modelBuilder.Entity<ProductEntity>()
            .Property(p => p.Enabled)
            .HasDefaultValue(true);

        modelBuilder.Entity<ProductCommentEntity>()
            .Property(pc => pc.IsConfirmed)
            .HasDefaultValue(false);

        // Seed - Roles
        modelBuilder.Entity<RoleEntity>().HasData(
            new RoleEntity
            {
                Id = 1,
                Name = "seller",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new RoleEntity
            {
                Id = 2,
                Name = "buyer",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new RoleEntity
            {
                Id = 3,
                Name = "admin",
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );

        // Seed - Admin User
        modelBuilder.Entity<UserEntity>().HasData(
            new UserEntity
            {
                Id = 1,
                Email = "admin@ecommerce.com",
                FirstName = "System",
                LastName = "Admin",
                Password = "123456",
                RoleId = 3,
                Enabled = true,
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );

        // Seed - Categories
        modelBuilder.Entity<CategoryEntity>().HasData(
            new CategoryEntity
            {
                Id = 1,
                Name = "Electronics",
                Color = "3498DB",
                IconCssClass = "fa-laptop",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 2,
                Name = "Clothing",
                Color = "E74C3C",
                IconCssClass = "fa-shirt",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 3,
                Name = "Books",
                Color = "9B59B6",
                IconCssClass = "fa-book",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 4,
                Name = "Home",
                Color = "1ABC9C",
                IconCssClass = "fa-house",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 5,
                Name = "Sports",
                Color = "F39C12",
                IconCssClass = "fa-football",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 6,
                Name = "Toys",
                Color = "2ECC71",
                IconCssClass = "fa-gamepad",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 7,
                Name = "Beauty",
                Color = "E84393",
                IconCssClass = "fa-heart",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 8,
                Name = "Automotive",
                Color = "34495E",
                IconCssClass = "fa-car",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 9,
                Name = "Garden",
                Color = "27AE60",
                IconCssClass = "fa-leaf",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new CategoryEntity
            {
                Id = 10,
                Name = "Food",
                Color = "D35400",
                IconCssClass = "fa-utensils",
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );
    }

    public DbSet<UserEntity> Users { get; set; }
    public DbSet<RoleEntity> Roles { get; set; }
    public DbSet<ProductEntity> Products { get; set; }
    public DbSet<ProductImageEntity> ProductImages { get; set; }
    public DbSet<ProductCommentEntity> ProductComments { get; set; }
    public DbSet<CategoryEntity> Categories { get; set; }
    public DbSet<CartItemEntity> CartItems { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }
    public DbSet<OrderItemEntity> OrderItems { get; set; }
    public DbSet<PasswordResetTokenEntity> PasswordResetTokens { get; set; }
}