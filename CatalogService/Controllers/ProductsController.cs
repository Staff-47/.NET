using CatalogService.Data;
using CatalogService.DTOs;
using CatalogService.Mappings;
using CatalogService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly CatalogDbContext _db;
    public ProductsController(CatalogDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(
        [FromQuery] string? q = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Products
            .Include(p => p.Detail)
            .Include(p => p.Images)
            .Include(p => p.ProductCategories)
                .ThenInclude(pc => pc.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(p => p.Name.Contains(q) || p.Sku.Contains(q));
        }

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(items.Select(p => p.ToDto()).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var p = await _db.Products
            .Include(x => x.Detail)
            .Include(x => x.Images)
            .Include(x => x.ProductCategories)
                .ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p is null) return NotFound();
        return Ok(p.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(ProductCreateDto dto)
    {
        var product = new Product
        {
            Sku = dto.Sku,
            Name = dto.Name,
            ShortDescription = dto.ShortDescription,
            Price = dto.Price,
            Currency = dto.Currency
        };

        if (dto.Detail is not null)
        {
            product.Detail = new ProductDetail
            {
                FullDescription = dto.Detail.FullDescription,
                Material = dto.Detail.Material,
                WeightKg = dto.Detail.WeightKg
            };
        }

        if (dto.ImageUrls is not null)
        {
            var i = 0;
            foreach (var url in dto.ImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
            {
                i++;
                product.Images.Add(new ProductImage { Url = url.Trim(), SortOrder = i });
            }
        }

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        // M:N categories (after product.Id exists)
        if (dto.CategoryIds is not null && dto.CategoryIds.Count > 0)
        {
            var validCategoryIds = await _db.Categories
                .Where(c => dto.CategoryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var categoryId in validCategoryIds.Distinct())
            {
                _db.ProductCategories.Add(new ProductCategory
                {
                    ProductId = product.Id,
                    CategoryId = categoryId
                });
            }
            await _db.SaveChangesAsync();
        }

        // Reload with includes for response
        var created = await _db.Products
            .Include(x => x.Detail)
            .Include(x => x.Images)
            .Include(x => x.ProductCategories)
                .ThenInclude(pc => pc.Category)
            .FirstAsync(x => x.Id == product.Id);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, ProductUpdateDto dto)
    {
        var p = await _db.Products
            .Include(x => x.Detail)
            .Include(x => x.Images)
            .Include(x => x.ProductCategories)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (p is null) return NotFound();

        p.Name = dto.Name;
        p.ShortDescription = dto.ShortDescription;
        p.Price = dto.Price;
        p.Currency = dto.Currency;
        p.UpdatedAtUtc = DateTime.UtcNow;

        // 1:1 detail
        if (dto.Detail is null)
        {
            p.Detail = null;
        }
        else
        {
            if (p.Detail is null)
                p.Detail = new ProductDetail { ProductId = p.Id };

            p.Detail.FullDescription = dto.Detail.FullDescription;
            p.Detail.Material = dto.Detail.Material;
            p.Detail.WeightKg = dto.Detail.WeightKg;
        }

        // 1:N images: replace
        if (dto.ImageUrls is not null)
        {
            _db.ProductImages.RemoveRange(p.Images);
            p.Images.Clear();
            var i = 0;
            foreach (var url in dto.ImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
            {
                i++;
                p.Images.Add(new ProductImage { Url = url.Trim(), SortOrder = i });
            }
        }

        // M:N categories: replace
        if (dto.CategoryIds is not null)
        {
            _db.ProductCategories.RemoveRange(p.ProductCategories);
            p.ProductCategories.Clear();

            var validCategoryIds = await _db.Categories
                .Where(c => dto.CategoryIds.Contains(c.Id))
                .Select(c => c.Id)
                .ToListAsync();

            foreach (var categoryId in validCategoryIds.Distinct())
            {
                p.ProductCategories.Add(new ProductCategory
                {
                    ProductId = p.Id,
                    CategoryId = categoryId
                });
            }
        }

        await _db.SaveChangesAsync();

        var updated = await _db.Products
            .Include(x => x.Detail)
            .Include(x => x.Images)
            .Include(x => x.ProductCategories)
                .ThenInclude(pc => pc.Category)
            .FirstAsync(x => x.Id == id);

        return Ok(updated.ToDto());
    }

    // Soft delete
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();

        p.IsDeleted = true;
        p.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
