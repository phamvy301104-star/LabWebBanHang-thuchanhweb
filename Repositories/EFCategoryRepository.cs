using Microsoft.EntityFrameworkCore;
using WebBanHang.Data;
using WebBanHang.Models;

namespace WebBanHang.Repositories;

public class EFCategoryRepository(ApplicationDbContext db) : ICategoryRepository
{
    public async Task<IEnumerable<Category>> GetAllAsync() =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Id).ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await db.Categories.FindAsync(id);

    // Sản phẩm đã xóa mềm vẫn giữ khóa ngoại (Restrict), nên phải tính cả chúng.
    public async Task<bool> HasProductsAsync(int id) =>
        await db.Products.IgnoreQueryFilters().AnyAsync(p => p.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        var existing = await db.Categories.FindAsync(category.Id);
        if (existing is null) return;
        existing.Name = category.Name;
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await db.Categories.FindAsync(id);
        if (category is null) return;
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
}
