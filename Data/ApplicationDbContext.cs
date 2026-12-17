using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SpareX.Models;

namespace SpareX.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Engine" },
            new Category { Id = 2, Name = "Brakes" },
            new Category { Id = 3, Name = "Oils" },
            new Category { Id = 4, Name = "Filters" },
            new Category { Id = 5, Name = "Batteries" },
            new Category { Id = 6, Name = "Car Care" });

        builder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Mazda Original Oil 5W-30", Description = "Genuine Mazda 5W-30 engine oil for dependable everyday protection.", Price = 1250.00m, StockQuantity = 40, CompatibleCarModel = "Mazda vehicles requiring 5W-30 oil", ImageUrl = "https://galonoleje.pl/133198-large_default/mazda-original-oil-ultra-5w30-1l-oryginalny-olej-silnikowy-oem.jpg", CategoryId = 3 },
            new Product { Id = 2, Name = "Air Filter", Description = "Replacement air filter for clean engine airflow.", Price = 450.00m, StockQuantity = 18, CompatibleCarModel = "Toyota Corolla 2015-2020", ImageUrl = "https://images.prom.ua/5060055124_w640_h640_filtr-vozdushnyj-cerato.jpg", CategoryId = 4 },
            new Product { Id = 3, Name = "Front Brake Pads", Description = "Durable front brake pads for reliable stopping.", Price = 1850.00m, StockQuantity = 8, CompatibleCarModel = "Honda Civic 2016-2021", ImageUrl = "https://exhibitorsearch.messefrankfurt.com/images/original/product_pictures/10000007202401/374124/1721705158819_2860351406.jpg", CategoryId = 2 },
            new Product { Id = 4, Name = "Car Battery 70Ah", Description = "Maintenance-free battery with a 70Ah capacity.", Price = 3500.00m, StockQuantity = 12, CompatibleCarModel = "Most mid-size cars", ImageUrl = "https://image.made-in-china.com/2f0j00KpgGPfQsFEzI/Jeje-12V-Maintenance-Free-Car-Battery-Cmf-57069-70ah-Beyonix-Sealed-Lead-Acid.jpg", CategoryId = 5 },
            new Product { Id = 5, Name = "Engine Air Intake Hose", Description = "Replacement hose for the engine air intake.", Price = 725.00m, StockQuantity = 5, CompatibleCarModel = "Ford Focus 2014-2018", ImageUrl = "https://oscaro.media/catalog/images/osc360/15837913/Lv2/img01.jpg", CategoryId = 1 });
    }
}
