using Lab2WebBanHang.Models;

namespace Lab2WebBanHang.Repositories;

public class MockCategoryRepository : ICategoryRepository
{
    private readonly List<Category> _categories =
    [
        new() { Id = 1, Name = "Laptop" },
        new() { Id = 2, Name = "Điện thoại" },
        new() { Id = 3, Name = "Phụ kiện" }
    ];

    public Task<IEnumerable<Category>> GetAllAsync() =>
        Task.FromResult<IEnumerable<Category>>(_categories);

    public Task<Category?> GetByIdAsync(int id) =>
        Task.FromResult(_categories.FirstOrDefault(c => c.Id == id));

    public Task AddAsync(Category category)
    {
        category.Id = _categories.Count == 0 ? 1 : _categories.Max(c => c.Id) + 1;
        _categories.Add(category);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Category category)
    {
        var index = _categories.FindIndex(c => c.Id == category.Id);
        if (index >= 0) _categories[index] = category;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _categories.RemoveAll(c => c.Id == id);
        return Task.CompletedTask;
    }
}
