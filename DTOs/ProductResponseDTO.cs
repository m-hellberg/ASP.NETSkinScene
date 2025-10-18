namespace SkinScene.DTOs;

public class ProductResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public string Image { get; set; } = string.Empty;
    public string Slug { get; set; } = null!;
    public int? CategoryId { get; set; } // nullable
}