using Microsoft.AspNetCore.Mvc;

namespace Lab2WebBanHang.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Product");
    public IActionResult Error() => View();
}
