using System.ComponentModel.DataAnnotations;

namespace Project.Models;

public class Book
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Author is required")]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Price is required")]
    [Range(0.01, 1000.00, ErrorMessage = "Price must be between 0.01 and 1000.00")]
    public decimal Price { get; set; }
}
