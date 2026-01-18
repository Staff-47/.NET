namespace CatalogService.Models;

public class Product : BaseEntity
{
    public required string Sku { get; set; }          // UNIQUE
    public required string Name { get; set; }
    public string? ShortDescription { get; set; }

    public decimal Price { get; set; }                // CHECK (Price > 0)
    public string Currency { get; set; } = "USD";    // CHECK (len=3)

    // 1:1
    public ProductDetail? Detail { get; set; }

    // 1:N
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();

    // M:N
    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}
