using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebBanHang.Helpers;

namespace WebBanHang.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = SD.Policy_ManageOrders)]
public class OrderController : Controller
{
    public IActionResult Index() => View();
}
