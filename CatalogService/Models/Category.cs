namespace CatalogService.Models;

public class Category : BaseEntity
{
    public required string Name { get; set; }

    // M:N with Product via ProductCategory
    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}
