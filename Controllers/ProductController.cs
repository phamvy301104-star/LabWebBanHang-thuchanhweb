using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Lab2WebBanHang.Models;
using Lab2WebBanHang.Repositories;
using Lab2WebBanHang.Services;

namespace Lab2WebBanHang.Controllers;

public class ProductController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IImageStorage imageStorage) : Controller
{
    public async Task<IActionResult> Index()
    {
        var products = await productRepository.GetAllAsync();
        return View(products);
    }

    public async Task<IActionResult> Display(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> Add()
    {
        await LoadCategoriesAsync();
        return View(new ProductFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(ProductFormViewModel model)
    {
        ValidateImages(model);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var product = new Product
        {
            Name = model.Name,
            Price = model.Price,
            Description = model.Description,
            CategoryId = model.CategoryId
        };

        if (model.ImageFile is not null)
            product.ImageUrl = await imageStorage.SaveAsync(model.ImageFile);

        foreach (var image in model.ImageFiles.Where(f => f.Length > 0))
        {
            if (imageStorage.IsValid(image, out var error))
                product.ImageUrls.Add(await imageStorage.SaveAsync(image));
            else
                ModelState.AddModelError(nameof(model.ImageFiles), error);
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        await productRepository.AddAsync(product);
        TempData["Message"] = $"Đã thêm sản phẩm {product.Name}";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();

        await LoadCategoriesAsync(product.CategoryId);
        return View(new ProductFormViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Description = product.Description,
            CategoryId = product.CategoryId,
            ImageUrl = product.ImageUrl
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, ProductFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        ValidateImages(model);
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var existing = await productRepository.GetByIdAsync(id);
        if (existing is null) return NotFound();

        existing.Name = model.Name;
        existing.Price = model.Price;
        existing.Description = model.Description;
        existing.CategoryId = model.CategoryId;

        if (model.ImageFile is not null)
            existing.ImageUrl = await imageStorage.SaveAsync(model.ImageFile);

        foreach (var image in model.ImageFiles.Where(f => f.Length > 0))
        {
            if (imageStorage.IsValid(image, out var error))
                existing.ImageUrls.Add(await imageStorage.SaveAsync(image));
            else
                ModelState.AddModelError(nameof(model.ImageFiles), error);
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        await productRepository.UpdateAsync(existing);
        TempData["Message"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await productRepository.DeleteAsync(id);
        TempData["Message"] = "Đã xóa sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidateImages(ProductFormViewModel model)
    {
        if (model.ImageFile is not null && !imageStorage.IsValid(model.ImageFile, out var error))
            ModelState.AddModelError(nameof(model.ImageFile), error);

        for (var i = 0; i < model.ImageFiles.Count; i++)
        {
            var file = model.ImageFiles[i];
            if (file.Length > 0 && !imageStorage.IsValid(file, out var multiImageError))
                ModelState.AddModelError(nameof(model.ImageFiles), multiImageError);
        }
    }

    private async Task LoadCategoriesAsync(int? selectedId = null)
    {
        var categories = await categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }
}
