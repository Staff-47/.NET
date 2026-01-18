namespace CatalogService.DTOs;

public record ProductCreateDto(
    string Sku,
    string Name,
    string? ShortDescription,
    decimal Price,
    string Currency,
    ProductDetailDto? Detail,
    List<int>? CategoryIds,
    List<string>? ImageUrls
);

public record ProductUpdateDto(
    string Name,
    string? ShortDescription,
    decimal Price,
    string Currency,
    ProductDetailDto? Detail,
    List<int>? CategoryIds,
    List<string>? ImageUrls
);

public record ProductDetailDto(
    string? FullDescription,
    string? Material,
    double? WeightKg
);

public record ProductDto(
    int Id,
    string Sku,
    string Name,
    string? ShortDescription,
    decimal Price,
    string Currency,
    ProductDetailDto? Detail,
    List<string> ImageUrls,
    List<CategoryDto> Categories
);
