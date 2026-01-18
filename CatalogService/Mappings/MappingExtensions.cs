using CatalogService.DTOs;
using CatalogService.Models;

namespace CatalogService.Mappings;

public static class MappingExtensions
{
    public static CategoryDto ToDto(this Category c) => new(c.Id, c.Name);

    public static ProductDto ToDto(this Product p)
    {
        return new ProductDto(
            p.Id,
            p.Sku,
            p.Name,
            p.ShortDescription,
            p.Price,
            p.Currency,
            p.Detail == null ? null : new ProductDetailDto(p.Detail.FullDescription, p.Detail.Material, p.Detail.WeightKg),
            p.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList(),
            p.ProductCategories.Select(pc => pc.Category.ToDto()).ToList()
        );
    }
}
