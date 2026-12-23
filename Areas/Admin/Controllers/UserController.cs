using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanHang.Helpers;
using WebBanHang.Models;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_AdminOnly)]
public class UserController(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTimeOffset.UtcNow;
        var users = await userManager.Users.OrderBy(u => u.Email).ToListAsync();
        var items = new List<UserListItemViewModel>();
        foreach (var user in users)
        {
            items.Add(new UserListItemViewModel
            {
                User = user,
                Roles = await userManager.GetRolesAsync(user),
                IsLocked = user.LockoutEnd is { } end && end > now
            });
        }
        return View(items);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        if (user.Id == userManager.GetUserId(User))
        {
            TempData["Message"] = "Không thể khóa tài khoản đang đăng nhập.";
            return RedirectToAction(nameof(Index));
        }

        var isLocked = user.LockoutEnd is { } end && end > DateTimeOffset.UtcNow;
        await userManager.SetLockoutEnabledAsync(user, true);
        await userManager.SetLockoutEndDateAsync(user, isLocked ? null : DateTimeOffset.MaxValue);
        // Đổi security stamp để phiên đăng nhập hiện có bị đăng xuất.
        await userManager.UpdateSecurityStampAsync(user);

        TempData["Message"] = isLocked ? $"Đã mở khóa {user.Email}." : $"Đã khóa {user.Email}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Roles(string id)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (IsCurrentUser(user)) return RejectSelfRoleChange();

        var currentRole = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        ViewBag.Roles = new SelectList(
            new[] { SD.Role_Admin, SD.Role_Employee, SD.Role_Customer }, currentRole);
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Roles(string id, string role)
    {
        var user = await userManager.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (IsCurrentUser(user)) return RejectSelfRoleChange();

        if (!await roleManager.RoleExistsAsync(role))
        {
            TempData["Message"] = "Vai trò không hợp lệ.";
            return RedirectToAction(nameof(Roles), new { id });
        }

        var currentRoles = await userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
            await userManager.RemoveFromRolesAsync(user, currentRoles);
        await userManager.AddToRoleAsync(user, role);
        await userManager.UpdateSecurityStampAsync(user);

        TempData["Message"] = $"Đã cập nhật vai trò của {user.Email} thành {role}.";
        return RedirectToAction(nameof(Index));
    }

    private bool IsCurrentUser(ApplicationUser user) => user.Id == userManager.GetUserId(User);

    private IActionResult RejectSelfRoleChange()
    {
        TempData["Message"] = "Không thể đổi vai trò của tài khoản đang đăng nhập.";
        return RedirectToAction(nameof(Index));
    }
}
