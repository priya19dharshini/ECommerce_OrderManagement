
using ECommerce.Api.Entities;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USER
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.IsActive)
                    .HasDefaultValue(true);

                entity.Property(u => u.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Users_Role",
                        "[Role] IN ('Admin', 'Customer')"));
            });

            // CATEGORY
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.CategoryName).IsUnique();

                entity.Property(c => c.IsActive)
                    .HasDefaultValue(true);
            });

            // PRODUCT
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price)
                    .HasColumnType("decimal(10,2)");

                entity.Property(p => p.IsActive)
                    .HasDefaultValue(true);

                entity.HasOne(p => p.Category)
                    .WithMany()
                    .HasForeignKey(p => p.CategoryId)
                    .IsRequired();

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Products_Price",
                        "[Price] > 0"));
            });

            // INVENTORY
            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasIndex(i => i.ProductId).IsUnique();

                entity.Property(i => i.LastUpdated)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(i => i.Product)
                    .WithOne()
                    .HasForeignKey<Inventory>(i => i.ProductId);

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_Inventory_AvailableStock",
                        "[AvailableStock] >= 0"));
            });

            // CART
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.HasIndex(c => c.UserId).IsUnique();

                entity.Property(c => c.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(c => c.User)
                    .WithOne()
                    .HasForeignKey<Cart>(c => c.UserId);
            });

            // CART ITEM
            modelBuilder.Entity<CartItem>(entity =>
            {
                entity.HasIndex(ci => new { ci.CartId, ci.ProductId })
                    .IsUnique();

                entity.HasOne(ci => ci.Cart)
                    .WithMany(c => c.CartItems)
                    .HasForeignKey(ci => ci.CartId);

                entity.HasOne(ci => ci.Product)
                    .WithMany()
                    .HasForeignKey(ci => ci.ProductId);

                entity.ToTable(table =>
                    table.HasCheckConstraint(
                        "CK_CartItems_Quantity",
                        "[Quantity] > 0"));
            });

            // ORDER
            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.TotalAmount)
                    .HasColumnType("decimal(10,2)");

                entity.Property(o => o.OrderDate)
                    .HasDefaultValueSql("GETDATE()");

                entity.HasOne(o => o.User)
                    .WithMany()
                    .HasForeignKey(o => o.UserId);

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_Orders_TotalAmount",
                        "[TotalAmount] >= 0");

                    table.HasCheckConstraint(
                        "CK_Orders_OrderStatus",
                        "[OrderStatus] IN ('Pending', 'Paid', 'Cancelled', 'Shipped', 'Delivered')");
                });
            });

            // ORDER ITEM
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Property(oi => oi.UnitPrice)
                    .HasColumnType("decimal(10,2)");

                entity.HasOne(oi => oi.Order)
                    .WithMany(o => o.OrderItems)
                    .HasForeignKey(oi => oi.OrderId);

                entity.HasOne(oi => oi.Product)
                    .WithMany()
                    .HasForeignKey(oi => oi.ProductId);

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_OrderItems_Quantity",
                        "[Quantity] > 0");

                    table.HasCheckConstraint(
                        "CK_OrderItems_UnitPrice",
                        "[UnitPrice] > 0");
                });
            });

            // PAYMENT
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(p => p.Amount)
                    .HasColumnType("decimal(10,2)");

                entity.HasOne(p => p.Order)
                    .WithMany(o => o.Payments)
                    .HasForeignKey(p => p.OrderId);

                entity.ToTable(table =>
                {
                    table.HasCheckConstraint(
                        "CK_Payments_Amount",
                        "[Amount] > 0");

                    table.HasCheckConstraint(
                        "CK_Payments_PaymentStatus",
                        "[PaymentStatus] IN ('Pending', 'Success', 'Failed', 'Refunded')");
                });
            });
        }
    }
}
