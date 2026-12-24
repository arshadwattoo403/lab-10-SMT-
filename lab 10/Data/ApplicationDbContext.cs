using Microsoft.EntityFrameworkCore;
using ProductsApi.Models;

namespace ProductsApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Description).HasMaxLength(500);
            entity.Property(p => p.Category).IsRequired().HasMaxLength(60);
            entity.Property(p => p.Price).HasPrecision(18, 2);

            entity.HasData(
                new Product
                {
                    Id = 1,
                    Name = "Wireless Ergonomic Mouse",
                    Description = "Compact Bluetooth mouse with silent clicks and adjustable DPI.",
                    Category = "Electronics",
                    Price = 29.99m,
                    StockQuantity = 45,
                    IsAvailable = true,
                    CreatedAt = new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 2,
                    Name = "Mechanical Keyboard",
                    Description = "Tenkeyless RGB keyboard with tactile brown switches and USB-C cable.",
                    Category = "Electronics",
                    Price = 89.50m,
                    StockQuantity = 20,
                    IsAvailable = true,
                    CreatedAt = new DateTime(2026, 1, 16, 12, 30, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 3,
                    Name = "Insulated Water Bottle",
                    Description = "Double-wall stainless steel bottle (750ml) keeps drinks cold for 24 hours.",
                    Category = "Accessories",
                    Price = 24.00m,
                    StockQuantity = 60,
                    IsAvailable = true,
                    CreatedAt = new DateTime(2026, 1, 18, 9, 15, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 4,
                    Name = "Standing Desk Converter",
                    Description = "Adjustable dual-tier workstation riser for laptop and external monitor.",
                    Category = "Office",
                    Price = 149.99m,
                    StockQuantity = 0,
                    IsAvailable = false,
                    CreatedAt = new DateTime(2026, 1, 20, 14, 45, 0, DateTimeKind.Utc)
                }
            );
        });
    }
}
