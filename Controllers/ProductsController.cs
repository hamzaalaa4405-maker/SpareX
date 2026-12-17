using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using SpareX.Data;
using SpareX.Models;

namespace SpareX.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private const long MaxImageSize = 10 * 1024 * 1024;
    private readonly IWebHostEnvironment _environment;
    private readonly ApplicationDbContext _db;

    public ProductsController(ApplicationDbContext db, IWebHostEnvironment environment)
    {
        _db = db;
        _environment = environment;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        // Return the full catalog so the search box and category filter can work instantly in the browser.
        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(category => category.Name).ToListAsync(), "Id", "Name", categoryId);
        ViewBag.Search = search;
        return View(await _db.Products.Include(product => product.Category).OrderBy(product => product.Name).ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id is null) return NotFound();
        var product = await _db.Products.Include(item => item.Category).FirstOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        ViewBag.AllowNewCategory = true;
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([Bind("Name,Description,Price,StockQuantity,CompatibleCarModel,CategoryId,NewCategoryName,ImageFile")] ProductCreateViewModel input)
    {
        Category? category = null;
        var newCategoryName = input.NewCategoryName?.Trim();

        if (input.CategoryId == -1)
        {
            if (string.IsNullOrWhiteSpace(newCategoryName))
            {
                ModelState.AddModelError(nameof(input.NewCategoryName), "Enter a name for the new category.");
            }
            else if (await _db.Categories.AnyAsync(item => item.Name == newCategoryName))
            {
                ModelState.AddModelError(nameof(input.NewCategoryName), "That category already exists. Choose it from the category list.");
            }
            else
            {
                category = new Category { Name = newCategoryName };
            }
        }
        else
        {
            category = await _db.Categories.FindAsync(input.CategoryId);
            if (category is null)
            {
                ModelState.AddModelError(nameof(input.CategoryId), "Choose an existing category or add a new one.");
            }
        }

        if (input.ImageFile is not null && !await IsSupportedImageAsync(input.ImageFile))
        {
            ModelState.AddModelError(nameof(input.ImageFile), "Choose a JPG, PNG, or WebP image up to 10 MB.");
        }

        if (ModelState.IsValid)
        {
            var imageUrl = input.ImageFile is null
                ? "/images/product-placeholder.svg"
                : await SaveImageAsync(input.ImageFile);
            var product = new Product
            {
                Name = input.Name,
                Description = input.Description,
                Price = input.Price,
                StockQuantity = input.StockQuantity,
                CompatibleCarModel = input.CompatibleCarModel,
                ImageUrl = imageUrl,
                Category = category!
            };

            if (input.CategoryId == -1)
            {
                _db.Categories.Add(category!);
            }
            _db.Add(product);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Do not leave an orphaned photo or unsaved entities if the database rejects the save.
                DeleteUploadedImage(imageUrl);
                _db.Entry(product).State = EntityState.Detached;
                if (input.CategoryId == -1 && category is not null)
                {
                    _db.Entry(category).State = EntityState.Detached;
                }

                ModelState.AddModelError(string.Empty,
                    "The product could not be saved to the database. Check that LocalDB is running, then try again.");
                await LoadCategories(input.CategoryId == -1 ? null : input.CategoryId);
                ViewBag.AllowNewCategory = true;
                return View(input);
            }

            TempData["SuccessMessage"] = "product added successfully";
            return RedirectToAction(nameof(Index));
        }
        await LoadCategories(input.CategoryId == -1 ? null : input.CategoryId);
        ViewBag.AllowNewCategory = true;
        return View(input);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null) return NotFound();
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await LoadCategories(product.CategoryId);
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Price,StockQuantity,CompatibleCarModel,CategoryId")] Product product, IFormFile? imageFile)
    {
        if (id != product.Id) return NotFound();
        var savedProduct = await _db.Products.FindAsync(id);
        if (savedProduct is null) return NotFound();

        if (!await _db.Categories.AnyAsync(category => category.Id == product.CategoryId))
        {
            ModelState.AddModelError(nameof(product.CategoryId), "Choose a valid category.");
        }

        if (imageFile is not null && !await IsSupportedImageAsync(imageFile))
        {
            ModelState.AddModelError("ImageFile", "Choose a JPG, PNG, or WebP image up to 10 MB.");
        }

        if (!ModelState.IsValid)
        {
            product.ImageUrl = savedProduct.ImageUrl;
            await LoadCategories(product.CategoryId);
            return View(product);
        }

        var originalImageUrl = savedProduct.ImageUrl;
        savedProduct.Name = product.Name;
        savedProduct.Description = product.Description;
        savedProduct.Price = product.Price;
        savedProduct.StockQuantity = product.StockQuantity;
        savedProduct.CompatibleCarModel = product.CompatibleCarModel;
        savedProduct.CategoryId = product.CategoryId;

        if (imageFile is not null)
        {
            savedProduct.ImageUrl = await SaveImageAsync(imageFile);
        }

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (imageFile is not null) DeleteUploadedImage(savedProduct.ImageUrl);
            savedProduct.ImageUrl = originalImageUrl;
            product.ImageUrl = originalImageUrl;
            ModelState.AddModelError(string.Empty,
                "The product could not be updated in the database. Check that LocalDB is running, then try again.");
            await LoadCategories(product.CategoryId);
            return View(product);
        }
        TempData["SuccessMessage"] = "product edited successfully";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return NotFound();
        var product = await _db.Products.Include(item => item.Category).FirstOrDefaultAsync(item => item.Id == id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAjax(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return Json(new { success = true, id });
    }

    private async Task LoadCategories(int? selectedId = null)
    {
        ViewBag.CategoryId = new SelectList(await _db.Categories.OrderBy(category => category.Name).ToListAsync(), "Id", "Name", selectedId);
    }

    private static async Task<bool> IsSupportedImageAsync(IFormFile image)
    {
        if (image.Length is <= 0 or > MaxImageSize) return false;

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (extension is not (".jpg" or ".jpeg" or ".png" or ".webp")) return false;

        var header = new byte[12];
        await using var stream = image.OpenReadStream();
        var read = 0;
        while (read < header.Length)
        {
            var count = await stream.ReadAsync(header.AsMemory(read));
            if (count == 0) break;
            read += count;
        }

        var isJpeg = (extension is ".jpg" or ".jpeg") && read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = extension == ".png" && read >= 8 && header.AsSpan(0, 8).SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
        var isWebp = extension == ".webp" && read == 12 && header[0] == 'R' && header[1] == 'I' && header[2] == 'F' && header[3] == 'F' && header[8] == 'W' && header[9] == 'E' && header[10] == 'B' && header[11] == 'P';

        return isJpeg || isPng || isWebp;
    }

    private async Task<string> SaveImageAsync(IFormFile image)
    {
        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var uploadDirectory = Path.Combine(webRoot, "uploads", "products");
        Directory.CreateDirectory(uploadDirectory);

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(uploadDirectory, fileName);
        try
        {
            await using var output = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
            await image.CopyToAsync(output);
        }
        catch
        {
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
            throw;
        }

        return $"/uploads/products/{fileName}";
    }

    private void DeleteUploadedImage(string imageUrl)
    {
        const string uploadPrefix = "/uploads/products/";
        if (!imageUrl.StartsWith(uploadPrefix, StringComparison.OrdinalIgnoreCase)) return;

        var fileName = Path.GetFileName(imageUrl);
        var webRoot = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
        var filePath = Path.Combine(webRoot, "uploads", "products", fileName);
        if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
    }
}
