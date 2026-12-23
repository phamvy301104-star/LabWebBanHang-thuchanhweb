using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Models;

namespace WebBanHang.Repositories;

public class EFProductRepository(ApplicationDbContext db) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAllAsync() =>
        await db.Products.Include(p => p.Category).AsNoTracking().OrderBy(p => p.Id).ToListAsync();

    public async Task<(IEnumerable<Product> Items, int TotalItems)> SearchPagedAsync(
        string? keyword, int? categoryId, int page, int pageSize)
    {
        IQueryable<Product> query = db.Products.Include(p => p.Category);

        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.Contains(keyword));

        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        var total = await query.CountAsync();
        var items = await query.AsNoTracking()
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<IEnumerable<Product>> GetDeletedAsync() =>
        await db.Products.IgnoreQueryFilters()
            .Include(p => p.Category)
            .AsNoTracking()
            .Where(p => p.IsDeleted)
            .OrderBy(p => p.Name)
            .ToListAsync();

    public async Task<Product?> GetByIdAsync(int id) =>
        await db.Products.Include(p => p.Category).Include(p => p.Images).FirstOrDefaultAsync(p => p.Id == id);

    public async Task AddAsync(Product product)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product, byte[] originalRowVersion)
    {
        db.Entry(product).Property(p => p.RowVersion).OriginalValue = originalRowVersion;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null) return;
        product.IsDeleted = true;
        await db.SaveChangesAsync();
    }

    public async Task RestoreAsync(int id)
    {
        var product = await db.Products.IgnoreQueryFilters().FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted);
        if (product is null) return;
        product.IsDeleted = false;
        await db.SaveChangesAsync();
    }

    public async Task<Product?> PermanentDeleteAsync(int id)
    {
        var product = await db.Products.IgnoreQueryFilters()
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == id && p.IsDeleted);
        if (product is null) return null;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return product;
    }
}
