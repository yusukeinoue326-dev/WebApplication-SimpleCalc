using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1_SimpleCalc.Models;

namespace WebApplication1_SimpleCalc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

// 画面上での計算処理
[HttpPost]
public IActionResult Calculate(int a, int b)
{
    ViewBag.Result = a + b;
    return View("Index");
}