namespace SkinScene.DTOs;

public class CategoryResponseDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string Image { get; set; } = string.Empty;
    public List<ProductResponseDTO> Products { get; set; } = new();
}