using ECommerceApp.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Infrastructure.Data;

public class ECommerceDbContext : DbContext
{
    public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.ImageUrl).HasMaxLength(200);
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Category);
        });

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.ShippingAddress).HasMaxLength(200);
            
            entity.HasOne(e => e.Customer)
                  .WithMany(e => e.Orders)
                  .HasForeignKey(e => e.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)").IsRequired();
            
            entity.HasOne(e => e.Order)
                  .WithMany(e => e.OrderItems)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
                  
            entity.HasOne(e => e.Product)
                  .WithMany(e => e.OrderItems)
                  .HasForeignKey(e => e.ProductId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Seed data
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Seed Categories and Products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "iPhone 15", Description = "Latest iPhone", Price = 999.99m, StockQuantity = 50, Category = "Electronics", ImageUrl = "/images/iphone15.jpg" },
            new Product { Id = 2, Name = "Samsung Galaxy S24", Description = "Latest Samsung phone", Price = 899.99m, StockQuantity = 30, Category = "Electronics", ImageUrl = "/images/galaxy-s24.jpg" },
            new Product { Id = 3, Name = "MacBook Pro", Description = "Apple laptop", Price = 1999.99m, StockQuantity = 20, Category = "Electronics", ImageUrl = "/images/macbook.jpg" },
            new Product { Id = 4, Name = "Nike Air Max", Description = "Running shoes", Price = 129.99m, StockQuantity = 100, Category = "Fashion", ImageUrl = "/images/nike-airmax.jpg" },
            new Product { Id = 5, Name = "Coffee Maker", Description = "Automatic coffee machine", Price = 79.99m, StockQuantity = 40, Category = "Home", ImageUrl = "/images/coffee-maker.jpg" }
        );

        // Seed Customers
        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FirstName = "Nguyễn", LastName = "Văn A", Email = "nguyenvana@example.com", PhoneNumber = "0901234567", Address = "123 Lê Lợi, Q1, TP.HCM" },
            new Customer { Id = 2, FirstName = "Trần", LastName = "Thị B", Email = "tranthib@example.com", PhoneNumber = "0907654321", Address = "456 Nguyễn Huệ, Q1, TP.HCM" }
        );
    }
}
