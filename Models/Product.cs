using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SpareX.Models;

public class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a product name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a description.")]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Price (LE)")]
    [Range(typeof(decimal), "0.01", "9999999", ErrorMessage = "Price must be greater than zero.")]
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Price { get; set; }

    [Range(0, 1000000, ErrorMessage = "Stock cannot be negative.")]
    public int StockQuantity { get; set; }

    [Required(ErrorMessage = "Enter a compatible car model.")]
    [StringLength(100)]
    public string CompatibleCarModel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter an image URL.")]
    [StringLength(500)]
    [ValidateNever]
    public string ImageUrl { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    // The category is loaded from the database and is not posted by product forms.
    [ValidateNever]
    public Category Category { get; set; } = null!;
}
