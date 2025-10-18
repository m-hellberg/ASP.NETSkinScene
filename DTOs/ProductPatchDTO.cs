using System.ComponentModel.DataAnnotations;

namespace SkinScene.DTOs;

public class ProductPatchDTO
{
    [Required]
    [MinLength(1)]
    public string Name { get; set; } = null!;

    [Required]
    [MinLength(1)]
    public string Description { get; set; } = null!;

    public decimal Price { get; set; }

    public string Image { get; set; } = string.Empty;

    [Required]
    [MinLength(1)]
    public string Slug { get; set; } = null!;

    public int? CategoryId { get; set; }
}