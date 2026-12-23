using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Models;

namespace WebBanHang.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    private static readonly DateTime SeedDate = new(2025, 1, 1);

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<IAuditable>())
        {
            if (entry.State == EntityState.Added)
                entry.Entity.CreatedAt = DateTime.Now;
            if (entry.State is EntityState.Added or EntityState.Modified)
                entry.Entity.UpdatedAt = DateTime.Now;
        }
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);

        builder.Entity<Product>()
            .HasQueryFilter(p => !p.IsDeleted);

        builder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<ProductImage>()
            .HasOne(i => i.Product)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ProductImage>()
            .HasQueryFilter(i => !i.Product!.IsDeleted);

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Laptop", CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Category { Id = 2, Name = "Điện thoại", CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Category { Id = 3, Name = "Phụ kiện", CreatedAt = SeedDate, UpdatedAt = SeedDate });

        builder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Dell Inspiron", Price = 15990000, Description = "Laptop văn phòng 14 inch", CategoryId = 1, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Product { Id = 2, Name = "iPhone 16", Price = 22490000, Description = "Điện thoại 6.1 inch", CategoryId = 2, CreatedAt = SeedDate, UpdatedAt = SeedDate },
            new Product { Id = 3, Name = "Tai nghe Bluetooth", Price = 990000, Description = "Tai nghe không dây", CategoryId = 3, CreatedAt = SeedDate, UpdatedAt = SeedDate });
    }
}

