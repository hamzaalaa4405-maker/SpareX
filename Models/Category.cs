using System.ComponentModel.DataAnnotations;

namespace SpareX.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a category name.")]
    [StringLength(60)]
    public string Name { get; set; } = string.Empty;

    // A category can contain many products.
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
