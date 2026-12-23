using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_ManageOrders)]
public class HomeController : Controller
{
    public IActionResult Index() =>
        RedirectToAction("Index", User.IsInRole(SD.Role_Admin) ? "Product" : "Order");
}
