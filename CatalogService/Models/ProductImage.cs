namespace CatalogService.Models;

public class ProductImage : BaseEntity
{
    public int ProductId { get; set; }
    public required string Url { get; set; }
    public int SortOrder { get; set; } = 0;

    public Product Product { get; set; } = null!;
}
