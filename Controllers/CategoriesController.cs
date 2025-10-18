using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkinScene.Data;
using SkinScene.DTOs;
using SkinScene.Models;

namespace SkinScene.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET /api/categories
    [HttpGet]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _context.Categories
            .Include(c => c.Products)
            .ToListAsync();

        var dtos = categories.Select(c => new CategoryResponseDTO
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Image = c.Image ?? string.Empty,
            Products = c.Products.Select(p => new ProductResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Image = p.Image ?? string.Empty,
                Slug = p.Slug,
                CategoryId = p.CategoryId
            }).ToList()
        }).ToList();

        return Ok(dtos);
    }

    // GET /api/categories/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var c = await _context.Categories
            .Include(cg => cg.Products)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (c == null) return NotFound();

        var dto = new CategoryResponseDTO
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Image = c.Image ?? string.Empty,
            Products = c.Products.Select(p => new ProductResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Image = p.Image ?? string.Empty,
                Slug = p.Slug,
                CategoryId = p.CategoryId
            }).ToList()
        };

        return Ok(dto);
    }

    [HttpGet("slug")]
    public async Task<IActionResult> GetCategoryBySlug([FromQuery] string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return BadRequest("Slug is required.");

        var c = await _context.Categories
            .Include(x => x.Products)
            .FirstOrDefaultAsync(x => x.Slug == slug);

        var list = new List<CategoryResponseDTO>();

        if (c != null)
        {
            var dto = new CategoryResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Image = c.Image ?? string.Empty,
                Products = c.Products.Select(p => new ProductResponseDTO
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Image = p.Image ?? string.Empty,
                    Slug = p.Slug,
                    CategoryId = p.CategoryId
                }).ToList()
            };

            list.Add(dto);
        }

        return Ok(list);
    }

    // POST /api/categories
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (await _context.Categories.AnyAsync(c => c.Slug == dto.Slug))
            return BadRequest("A category with this slug already exists.");

        var c = new Category
        {
            Name = dto.Name,
            Slug = dto.Slug,
            Image = dto.Image ?? string.Empty
        };

        _context.Categories.Add(c);
        await _context.SaveChangesAsync();

        var response = new CategoryResponseDTO
        {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug,
            Image = c.Image,
            Products = new List<ProductResponseDTO>()
        };

        return CreatedAtAction(nameof(GetCategoryById), new { id = c.Id }, response);
    }

    // PATCH /api/categories/{id}
    [HttpPatch("{id}")]
    [Authorize]
    public async Task<IActionResult> PatchCategory(int id, [FromBody] JsonPatchDocument<CategoryPatchDTO> patchDoc)
    {
        if (patchDoc == null)
            return BadRequest("Patch document cannot be null.");

        var category = await _context.Categories.FindAsync(id);
        if (category == null) return Ok(new List<Category>());

        var dto = new CategoryPatchDTO
        {
            Name = category.Name,
            Slug = category.Slug,
            Image = category.Image
        };

        patchDoc.ApplyTo(dto, ModelState);

        if (!TryValidateModel(dto))
        {
            return BadRequest(new
            {
                message = "Felaktig information. Kontrollera fälten.",
                errors = ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(e => e.Key, e => e.Value!.Errors.Select(er => er.ErrorMessage))
            });
        }

        category.Name = dto.Name;
        category.Slug = dto.Slug;
        category.Image = dto.Image ?? category.Image ?? string.Empty;

        await _context.SaveChangesAsync();

        var response = new CategoryResponseDTO
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Image = category.Image,
            Products = category.Products.Select(p => new ProductResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Image = p.Image ?? string.Empty,
                Slug = p.Slug,
                CategoryId = p.CategoryId
            }).ToList()
        };

        return Ok(response);
    }

    // DELETE /api/categories/{id}
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var c = await _context.Categories.FindAsync(id);
        if (c == null) return NotFound();

        _context.Categories.Remove(c);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    // PUT /api/categories/{categoryId}/products/{productId}
    [HttpPut("{categoryId}/products/{productId}")]
    [Authorize]
    public async Task<IActionResult> AddProductToCategory(int categoryId, int productId)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category == null) return NotFound($"Category {categoryId} not found.");

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound($"Product {productId} not found.");

        product.CategoryId = categoryId;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Product assigned to category." });
    }

    // DELETE /api/categories/{categoryId}/products/{productId}
    [HttpDelete("{categoryId}/products/{productId}")]
    [Authorize]
    public async Task<IActionResult> RemoveProductFromCategory(int categoryId, int productId)
    {
        var category = await _context.Categories.FindAsync(categoryId);
        if (category == null) return NotFound();

        var product = await _context.Products.FindAsync(productId);
        if (product == null) return NotFound();

        product.CategoryId = null;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}