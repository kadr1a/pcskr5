using Microsoft.EntityFrameworkCore;
using ProductStore.Shared.Models;

namespace ProductStore.Server.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).HasMaxLength(1000);
            entity.Property(p => p.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Ноутбук", Description = "15.6\", 16 ГБ RAM", Price = 89990m, Stock = 12 },
            new Product { Id = 2, Name = "Мышь", Description = "Беспроводная, эргономичная", Price = 2490m, Stock = 45 },
            new Product { Id = 3, Name = "Клавиатура", Description = "Механическая, RGB", Price = 5990m, Stock = 20 }
        );
    }
}
