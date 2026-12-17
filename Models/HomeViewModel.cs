namespace SpareX.Models;

public class HomeViewModel
{
    public int ProductCount { get; set; }
    public int CategoryCount { get; set; }
    public int LowStockCount { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<Product> LatestProducts { get; set; } = new();
    public List<Product> LowStockProducts { get; set; } = new();
}
