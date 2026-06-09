using FurnitureStore.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStore.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
        public DbSet<Review> Reviews => Set<Review>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Иерархия категорий с мягким ограничением удаления (Restrict)
            builder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.Children)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Уникальные составные индексы для предотвращения дубликатов
            builder.Entity<CartItem>()
                .HasIndex(c => new { c.UserId, c.ProductId })
                .IsUnique();

            builder.Entity<WishlistItem>()
                .HasIndex(w => new { w.UserId, w.ProductId })
                .IsUnique();

            builder.Entity<Review>()
                .HasIndex(r => new { r.UserId, r.ProductId })
                .IsUnique();

            // Конфигурация точности для денежных типов (decimal(18,2))
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Product>()
                .Property(p => p.DiscountPrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderItem>()
                .Property(oi => oi.UnitPrice)
                .HasColumnType("decimal(18,2)");
        }
    }
}

//using FurnitureStore.Models;
//using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore;

//namespace FurnitureStore.Data
//{
//    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
//    {
//        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//            : base(options) { }

//        public DbSet<Category> Categories => Set<Category>();
//        public DbSet<Product> Products => Set<Product>();
//        public DbSet<ProductImage> ProductImages => Set<ProductImage>();
//        public DbSet<CartItem> CartItems => Set<CartItem>();
//        public DbSet<Order> Orders => Set<Order>();
//        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
//        public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
//        public DbSet<Review> Reviews => Set<Review>();

//        protected override void OnModelCreating(ModelBuilder builder)
//        {
//            base.OnModelCreating(builder);

//            builder.Entity<Category>()
//                .HasOne(c => c.ParentCategory)
//                .WithMany(c => c.Children)
//                .HasForeignKey(c => c.ParentCategoryId)
//                .OnDelete(DeleteBehavior.Restrict);

//            builder.Entity<CartItem>()
//                .HasIndex(c => new { c.UserId, c.ProductId })
//                .IsUnique();

//            builder.Entity<WishlistItem>()
//                .HasIndex(w => new { w.UserId, w.ProductId })
//                .IsUnique();

//            builder.Entity<Review>()
//                .HasIndex(r => new { r.UserId, r.ProductId })
//                .IsUnique();

//            builder.Entity<Product>()
//                .Property(p => p.Price)
//                .HasColumnType("decimal(18,2)");

//            builder.Entity<Product>()
//                .Property(p => p.DiscountPrice)
//                .HasColumnType("decimal(18,2)");

//            builder.Entity<Order>()
//                .Property(o => o.TotalAmount)
//                .HasColumnType("decimal(18,2)");

//            builder.Entity<OrderItem>()
//                .Property(oi => oi.UnitPrice)
//                .HasColumnType("decimal(18,2)");
//        }
//    }
//}
