using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpareX.Data;
using SpareX.Models;

namespace SpareX.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;

    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            ProductCount = await _db.Products.CountAsync(),
            CategoryCount = await _db.Categories.CountAsync(),
            LowStockCount = await _db.Products.CountAsync(product => product.StockQuantity <= 5),
            Categories = await _db.Categories.OrderBy(category => category.Name).ToListAsync(),
            LatestProducts = await _db.Products.Include(product => product.Category)
                .OrderByDescending(product => product.Id).Take(4).ToListAsync(),
            LowStockProducts = await _db.Products.Where(product => product.StockQuantity <= 5)
                .OrderBy(product => product.StockQuantity).Take(5).ToListAsync()
        };
        return View(model);
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
