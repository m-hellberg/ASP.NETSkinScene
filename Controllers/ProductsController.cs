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
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ProductsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET /api/products?page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page <= 0 || pageSize <= 0)
            return BadRequest("Page and pageSize must be positive numbers.");

        var products = await _context.Products
            .Include(p => p.Category)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var response = products.Select(p => new ProductResponseDTO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Image = p.Image ?? string.Empty,
            Slug = p.Slug,
            CategoryId = p.CategoryId
        }).ToList();

        return Ok(response);
    }

    // GET /api/products/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProductById(int id)
    {
        var p = await _context.Products
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p == null) return NotFound();

        var dto = new ProductResponseDTO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Image = p.Image ?? string.Empty,
            Slug = p.Slug,
            CategoryId = p.CategoryId
        };

        return Ok(dto);
    }

    // GET /api/products/slug?slug=...
    [HttpGet("slug")]
    public async Task<IActionResult> GetProductBySlug([FromQuery] string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return BadRequest("Slug is required.");

        var products = await _context.Products
            .Include(x => x.Category)
            .Where(x => x.Slug == slug)
            .ToListAsync();

        // Mappa till DTO
        var response = products.Select(p => new ProductResponseDTO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Image = p.Image ?? string.Empty,
            Slug = p.Slug,
            CategoryId = p.CategoryId
        }).ToList();

        return Ok(response);
    }

    // POST /api/products
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateProduct([FromBody] ProductDTO dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        // kontroll att category finns
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists) return BadRequest($"Category with id {dto.CategoryId} does not exist.");

        // kontrollera unik slug
        if (await _context.Products.AnyAsync(p => p.Slug == dto.Slug))
            return BadRequest("A product with this slug already exists.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Image = dto.Image ?? string.Empty,
            Slug = dto.Slug,
            CategoryId = dto.CategoryId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        var response = new ProductResponseDTO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Image = product.Image,
            Slug = product.Slug,
            CategoryId = product.CategoryId
        };

        return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, response);
    }

    [HttpPatch("{id}")]
    [Authorize]
    public async Task<IActionResult> PatchProduct(int id, [FromBody] JsonPatchDocument<ProductPatchDTO> patchDoc)
    {
        if (patchDoc == null)
            return BadRequest("Patch document cannot be null.");

        var product = await _context.Products.FindAsync(id);
        if (product == null)
            return Ok(new List<Product>());

        // Mappa till DTO
        var productDto = new ProductPatchDTO
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Image = product.Image,
            Slug = product.Slug,
            CategoryId = product.CategoryId
        };

        patchDoc.ApplyTo(productDto, ModelState);

        if (!TryValidateModel(productDto))
        {
            return BadRequest(new
            {
                message = "Felaktig information. Kontrollera fälten.",
                errors = ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(e => e.Key, e => e.Value!.Errors.Select(er => er.ErrorMessage))
            });
        }

        product.Name = productDto.Name;
        product.Description = productDto.Description;
        product.Price = productDto.Price;
        product.Image = productDto.Image;
        product.Slug = productDto.Slug;
        product.CategoryId = productDto.CategoryId;

        await _context.SaveChangesAsync();

        var response = new ProductResponseDTO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Image = product.Image,
            Slug = product.Slug,
            CategoryId = product.CategoryId
        };

        return Ok(response);
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}