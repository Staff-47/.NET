namespace CatalogService.Models;

public class ProductDetail
{
    // PK == FK (1:1)
    public int ProductId { get; set; }

    public string? FullDescription { get; set; }
    public string? Material { get; set; }
    public double? WeightKg { get; set; }

    public Product Product { get; set; } = null!;
}
