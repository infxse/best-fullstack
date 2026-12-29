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
    int StockCount,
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

public record CredentialsRequest(
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(128)] string Password
);
public record UserDto(string Email, bool IsAdmin);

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
    [Required, StringLength(200)] string Name,
    [StringLength(200)] string? Slug,
    [Required, StringLength(4000)] string Description,
    [Range(0, 1_000_000)] decimal Price,
    [Range(0, 1_000_000)] decimal? CompareAtPrice,
    [ImageUrl] string? ImageUrl,
    [StringLength(200)] string? Tags,
    bool IsFeatured,
    int CategoryId,
    [Range(0, int.MaxValue)] int StockCount = 100
);

public record UpdateProductRequest(
    [StringLength(200, MinimumLength = 1)] string? Name,
    [StringLength(4000)] string? Description,
    [Range(0, 1_000_000)] decimal? Price,
    [Range(0, 1_000_000)] decimal? CompareAtPrice,
    [ImageUrl] string? ImageUrl,
    [StringLength(200)] string? Tags,
    bool? IsFeatured,
    bool? InStock,
    [Range(0, int.MaxValue)] int? StockCount,
    int? CategoryId
);


public record CreateCategoryRequest([Required, StringLength(100)] string Name, string? Slug, string? Description, string? Icon);
public record UpdateCategoryRequest(string? Name, string? Description, string? Icon);
