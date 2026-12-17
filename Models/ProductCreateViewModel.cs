using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SpareX.Models;

// Adds the optional category name used only on the admin Create page.
public class ProductCreateViewModel : Product
{
    [Display(Name = "Product image")]
    public IFormFile? ImageFile { get; set; }

    [StringLength(60, ErrorMessage = "A category name can have at most 60 characters.")]
    [Display(Name = "New category name")]
    public string? NewCategoryName { get; set; }
}
