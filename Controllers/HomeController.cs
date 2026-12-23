using Microsoft.AspNetCore.Mvc;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Controllers;

public class HomeController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository) : Controller
{
    public async Task<IActionResult> Index(int? categoryId)
    {
        var products = (await productRepository.GetAllAsync()).ToList();
        if (categoryId is not null)
            products = products.Where(p => p.CategoryId == categoryId).ToList();

        ViewBag.Categories = await categoryRepository.GetAllAsync();
        ViewBag.SelectedCategoryId = categoryId;
        return View(products);
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        return product is null ? NotFound() : View(product);
    }

    public IActionResult Error() => View();
}
