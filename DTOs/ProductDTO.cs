namespace SkinScene.DTOs;

public class ProductDTO
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public string? Image { get; set; }
    public string Slug { get; set; } = null!;
    public int CategoryId { get; set; }
}