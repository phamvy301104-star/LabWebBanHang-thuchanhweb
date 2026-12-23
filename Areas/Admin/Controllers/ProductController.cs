using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Repositories;
using WebBanHang.Services;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_AdminOnly)]
public class ProductController(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository,
    IImageStorage imageStorage) : Controller
{
    public async Task<IActionResult> Index(string? keyword, int? categoryId, int page = 1)
    {
        const int pageSize = 8;
        page = Math.Max(1, page);

        var (items, total) = await productRepository.SearchPagedAsync(keyword, categoryId, page, pageSize);
        await LoadCategoriesAsync(categoryId);

        return View(new ProductListViewModel
        {
            Items = items,
            Keyword = keyword,
            CategoryId = categoryId,
            Page = page,
            PageSize = pageSize,
            TotalItems = total
        });
    }

    public async Task<IActionResult> Trash()
    {
        var deleted = await productRepository.GetDeletedAsync();
        return View(deleted);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id)
    {
        await productRepository.RestoreAsync(id);
        TempData["Message"] = "Đã khôi phục sản phẩm.";
        return RedirectToAction(nameof(Trash));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> PermanentDelete(int id)
    {
        var product = await productRepository.PermanentDeleteAsync(id);
        if (product is null) return NotFound();

        imageStorage.Delete(product.ImageUrl);
        foreach (var image in product.Images)
            imageStorage.Delete(image.Url);

        TempData["Message"] = "Đã xóa vĩnh viễn sản phẩm và ảnh liên quan.";
        return RedirectToAction(nameof(Trash));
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
            product.Images.Add(new ProductImage { Url = await imageStorage.SaveAsync(image) });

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
            ImageUrl = product.ImageUrl,
            RowVersion = product.RowVersion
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

        var oldImageUrl = existing.ImageUrl;
        var uploadedUrls = new List<string>();

        if (model.ImageFile is not null)
        {
            existing.ImageUrl = await imageStorage.SaveAsync(model.ImageFile);
            uploadedUrls.Add(existing.ImageUrl);
        }

        foreach (var image in model.ImageFiles.Where(f => f.Length > 0))
        {
            var url = await imageStorage.SaveAsync(image);
            existing.Images.Add(new ProductImage { Url = url });
            uploadedUrls.Add(url);
        }

        try
        {
            await productRepository.UpdateAsync(existing, model.RowVersion);
        }
        catch (DbUpdateConcurrencyException)
        {
            foreach (var url in uploadedUrls)
                imageStorage.Delete(url);

            ModelState.AddModelError(string.Empty, "Dữ liệu đã bị người khác thay đổi. Vui lòng tải lại trang.");
            await LoadCategoriesAsync(model.CategoryId);
            return View(model);
        }

        if (existing.ImageUrl != oldImageUrl)
            imageStorage.Delete(oldImageUrl);

        TempData["Message"] = "Đã cập nhật sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await productRepository.GetByIdAsync(id);
        if (product is null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = SD.Policy_DeleteProducts)]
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
