using System.ComponentModel.DataAnnotations;

namespace SkinScene.DTOs;

public class CategoryPatchDTO
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Slug { get; set; } = null!;

    [Url]
    public string? Image { get; set; }
}