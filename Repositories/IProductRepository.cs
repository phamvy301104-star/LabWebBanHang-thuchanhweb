using WebBanHang.Models;

namespace WebBanHang.Repositories;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<(IEnumerable<Product> Items, int TotalItems)> SearchPagedAsync(string? keyword, int? categoryId, int page, int pageSize);
    Task<IEnumerable<Product>> GetDeletedAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product, byte[] originalRowVersion);
    Task DeleteAsync(int id);
    Task RestoreAsync(int id);
    Task<Product?> PermanentDeleteAsync(int id);
}
