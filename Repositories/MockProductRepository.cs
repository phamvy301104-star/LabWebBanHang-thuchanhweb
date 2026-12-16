using Lab2WebBanHang.Models;

namespace Lab2WebBanHang.Repositories;

public class MockProductRepository : IProductRepository
{
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Laptop Dell Inspiron", Price = 15990000, Description = "Laptop văn phòng 14 inch", CategoryId = 1 },
        new() { Id = 2, Name = "iPhone 16", Price = 22490000, Description = "Điện thoại 6.1 inch", CategoryId = 2 },
        new() { Id = 3, Name = "Tai nghe Bluetooth", Price = 990000, Description = "Tai nghe không dây", CategoryId = 3 }
    ];

    public Task<IEnumerable<Product>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Product>>(_products);

    public Task<Product?> GetByIdAsync(int id) =>
        Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task AddAsync(Product product)
    {
        product.Id = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Product product)
    {
        var index = _products.FindIndex(p => p.Id == product.Id);
        if (index >= 0) _products[index] = product;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _products.RemoveAll(p => p.Id == id);
        return Task.CompletedTask;
    }
}
