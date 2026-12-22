namespace api.Dtos;

using System.ComponentModel.DataAnnotations;
using api.Services;

public record ProductListDto(
    int Id,
    string Name,
    string Slug,
    string Description,
    decimal Price,
    decimal? CompareAtPrice,
    string ImageUrl,
    bool IsFeatured,
    bool InStock,
    double Rating,
    int ReviewCount,
    string CategoryName,
    string CategorySlug,
    string Tags
);

public record ProductDetailDto(
    int Id,
    string Name,
    string Slug,
    string Description,
    decimal Price,
    decimal? CompareAtPrice,
    string ImageUrl,
    string? ImageAlt,
    bool IsFeatured,
    bool InStock,
    int StockCount,
    double Rating,
    int ReviewCount,
    string CategoryName,
    string CategorySlug,
    string Tags,
    List<ReviewDto> Reviews
);

public record ReviewDto(
    int Id,
    string Author,
    string Content,
    int Rating,
    DateTime CreatedAt
);

public record CategoryDto(
    int Id,
    string Name,
    string Slug,
    string Description,
    string Icon,
    int ProductCount
);

public record PaginatedResult<T>(
    List<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);

public record CartItemDto(
    int ProductId,
    string Name,
    decimal Price,
    string ImageUrl,
    int Quantity
);

public record AddToCartRequest(int ProductId, [Range(1, CartStore.MaxQuantity)] int Quantity = 1);
public record UpdateCartRequest([Range(int.MinValue, CartStore.MaxQuantity)] int Quantity);

public record CreateProductRequest(
    string Name,
    string? Slug,
    string Description,
    decimal Price,
    decimal? CompareAtPrice,
    string? ImageUrl,
    string? Tags,
    bool IsFeatured,
    int CategoryId
);

public record UpdateProductRequest(
    string? Name,
    string? Description,
    decimal? Price,
    decimal? CompareAtPrice,
    string? ImageUrl,
    string? Tags,
    bool? IsFeatured,
    bool? InStock,
    int? StockCount,
    int? CategoryId
);


public record CreateCategoryRequest(string Name, string? Slug, string? Description, string? Icon);
public record UpdateCategoryRequest(string? Name, string? Description, string? Icon);
