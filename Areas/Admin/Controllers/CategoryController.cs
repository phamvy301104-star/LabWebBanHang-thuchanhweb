using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;
using WebBanHang.Models;
using WebBanHang.Repositories;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_AdminOnly)]
public class CategoryController(
    ICategoryRepository categoryRepository) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await categoryRepository.GetAllAsync());

    [HttpGet]
    public IActionResult Add() => View(new Category());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Category model)
    {
        if (!ModelState.IsValid) return View(model);
        await categoryRepository.AddAsync(model);
        TempData["Message"] = "Đã thêm danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        return category is null ? NotFound() : View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, Category model)
    {
        if (id != model.Id) return NotFound();
        if (!ModelState.IsValid) return View(model);
        await categoryRepository.UpdateAsync(model);
        TempData["Message"] = "Đã cập nhật danh mục.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null) return NotFound();

        if (await categoryRepository.HasProductsAsync(id))
        {
            TempData["Message"] = "Không thể xóa danh mục đang có sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        return View(category);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (await categoryRepository.HasProductsAsync(id))
        {
            TempData["Message"] = "Không thể xóa danh mục đang có sản phẩm.";
            return RedirectToAction(nameof(Index));
        }

        await categoryRepository.DeleteAsync(id);
        TempData["Message"] = "Đã xóa danh mục.";
        return RedirectToAction(nameof(Index));
    }
}
