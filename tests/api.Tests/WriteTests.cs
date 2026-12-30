using System.Net;
using System.Net.Http.Headers;
using api.Dtos;

namespace api.Tests;

public sealed class WriteTests : IAsyncLifetime, IDisposable
{
    private readonly ShopFactory _shop = new();
    private HttpClient _client = null!;

    public async Task InitializeAsync() => _client = await _shop.CreateAdminClientAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    public void Dispose() => _shop.Dispose();

    private static object NewProduct(string? slug = null) =>
        new { name = "Tom & Jerry's Mug", slug, description = "d", price = 5, categoryId = 1 };

    [Theory]
    [InlineData(null, "tom-and-jerrys-mug")]
    [InlineData("../../etc/passwd", "etc-passwd")]
    public async Task Creates_products_with_safe_slugs(string? slug, string expected)
    {
        var response = await _client.PostAsJsonAsync("/api/products", NewProduct(slug));
        var product = await response.Content.ReadFromJsonAsync<ProductDetailDto>();
        Assert.Equal(expected, product!.Slug);
    }

    [Theory]
    [InlineData("/api/products")]
    [InlineData("/api/categories")]
    public async Task Creates_entries_with_umlauts_and_an_ascii_location(string url)
    {
        var response = await _client.PostAsJsonAsync(url,
            new { name = "Müsli", description = "d", price = 5, categoryId = 1 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var location = response.Headers.Location!.OriginalString;
        Assert.All(location, c => Assert.True(c < 128, $"Non-ASCII character in Location: {location}"));
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(response.Headers.Location)).StatusCode);
    }

    [Fact]
    public async Task Creates_products_with_a_stock_count_that_defaults_to_100()
    {
        var product = await (await _client.PostAsJsonAsync("/api/products", NewProduct("with-default")))
            .Content.ReadFromJsonAsync<ProductDetailDto>();
        Assert.Equal(100, product!.StockCount);

        var custom = await (await _client.PostAsJsonAsync("/api/products",
            new { name = "Few", description = "d", price = 5, categoryId = 1, stockCount = 7 }))
            .Content.ReadFromJsonAsync<ProductDetailDto>();
        Assert.Equal(7, custom!.StockCount);

        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync("/api/products",
            new { name = "Neg", description = "d", price = 5, categoryId = 1, stockCount = -1 })).StatusCode);
    }

    [Fact]
    public async Task A_compare_at_price_of_zero_removes_the_sale_price_and_null_keeps_it()
    {
        (await _client.PutAsJsonAsync("/api/products/sample-product-two", new { name = "Renamed", compareAtPrice = (decimal?)null }))
            .EnsureSuccessStatusCode();
        var kept = await _client.GetFromJsonAsync<ProductDetailDto>("/api/products/sample-product-two");
        Assert.Equal(59.99m, kept!.CompareAtPrice);

        (await _client.PutAsJsonAsync("/api/products/sample-product-two", new { compareAtPrice = 0 }))
            .EnsureSuccessStatusCode();
        var removed = await _client.GetFromJsonAsync<ProductDetailDto>("/api/products/sample-product-two");
        Assert.Null(removed!.CompareAtPrice);
    }

    [Fact]
    public async Task Rejects_invalid_products() =>
        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PostAsJsonAsync("/api/products",
            new { name = "", description = "d", price = -1, categoryId = 1 })).StatusCode);

    [Theory]
    [InlineData("/images/products/../../../secret.txt")]
    [InlineData("javascript:alert(1)")]
    public async Task Rejects_dangerous_image_urls(string imageUrl) =>
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PutAsJsonAsync("/api/images/products/1/url", new { imageUrl })).StatusCode);

    [Fact]
    public async Task Finds_products_by_a_tag_with_a_space()
    {
        (await _client.PutAsJsonAsync("/api/products/sample-product-one", new { tags = "new, limited edition" }))
            .EnsureSuccessStatusCode();
        var page = await _client.GetFromJsonAsync<PaginatedResult<ProductListDto>>("/api/products?tag=limited%20edition");
        Assert.Equal("sample-product-one", Assert.Single(page!.Items).Slug);
    }

    private static readonly Dictionary<string, byte[]> Samples = new()
    {
        ["image/jpeg"] = [0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0, 0, 0, 0],
        ["image/png"] = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0],
        ["image/webp"] = [.. "RIFF"u8, 0, 0, 0, 0, .. "WEBP"u8],
        ["image/avif"] = [0, 0, 0, 0x1C, .. "ftypavif"u8],
    };

    private Task<HttpResponseMessage> Post(string type, byte[] bytes)
    {
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(type);
        var form = new MultipartFormDataContent { { file, "file", "x" } };
        return _client.PostAsync("/api/images/products/1", form);
    }

    [Theory]
    [InlineData("image/jpeg", ".jpg")]
    [InlineData("image/png", ".png")]
    [InlineData("image/webp", ".webp")]
    [InlineData("image/avif", ".avif")]
    public async Task Accepts_each_image_format(string type, string ext)
    {
        (await Post(type, Samples[type])).EnsureSuccessStatusCode();
        Assert.True(File.Exists(Path.Combine(_shop.ImagesDir, "sample-product-one" + ext)));
    }

    [Theory]
    [InlineData("image/png", new byte[] { 1, 2, 3 })]
    [InlineData("image/png", new byte[0])]
    [InlineData("image/jpeg", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0 })]
    public async Task Rejects_files_that_are_not_the_claimed_image_and_keeps_the_old_one(string type, byte[] bytes)
    {
        await Upload("image/jpeg");
        var response = await Post(type, bytes);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("error", await response.Content.ReadAsStringAsync());
        Assert.Equal("sample-product-one.jpg", Path.GetFileName(Assert.Single(Directory.GetFiles(_shop.ImagesDir))));
    }

    [Fact]
    public async Task Uploads_and_removes_an_image()
    {
        var file = new ByteArrayContent(Samples["image/png"]);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        using var form = new MultipartFormDataContent { { file, "file", "x.png" } };
        (await _client.PostAsync("/api/images/products/1", form)).EnsureSuccessStatusCode();
        var path = Path.Combine(_shop.ImagesDir, "sample-product-one.png");
        Assert.True(File.Exists(path));

        (await _client.DeleteAsync("/api/images/products/1")).EnsureSuccessStatusCode();
        Assert.False(File.Exists(path));
    }

    private async Task Upload(string type)
    {
        (await Post(type, Samples[type])).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Replacing_an_image_deletes_the_old_format()
    {
        await Upload("image/jpeg");
        await Upload("image/png");
        Assert.Equal("sample-product-one.png", Path.GetFileName(Assert.Single(Directory.GetFiles(_shop.ImagesDir))));
    }

    [Fact]
    public async Task Removing_an_external_image_does_not_bring_back_an_old_upload()
    {
        await Upload("image/jpeg");
        (await _client.PutAsJsonAsync("/api/images/products/1/url", new { imageUrl = "https://example.com/a.jpg" }))
            .EnsureSuccessStatusCode();
        (await _client.DeleteAsync("/api/images/products/1")).EnsureSuccessStatusCode();
        Assert.Empty(Directory.GetFiles(_shop.ImagesDir));
    }

    [Fact]
    public async Task Removing_an_image_keeps_the_file_of_another_product()
    {
        await Upload("image/jpeg");
        (await _client.PutAsJsonAsync("/api/images/products/2/url", new { imageUrl = "/images/products/sample-product-one.jpg" }))
            .EnsureSuccessStatusCode();
        (await _client.DeleteAsync("/api/images/products/2")).EnsureSuccessStatusCode();

        Assert.True(File.Exists(Path.Combine(_shop.ImagesDir, "sample-product-one.jpg")));
        var products = await _client.GetFromJsonAsync<System.Text.Json.JsonElement>("/api/images/products");
        var first = products.EnumerateArray().Single(p => p.GetProperty("id").GetInt32() == 1);
        Assert.Equal("/images/products/sample-product-one.jpg", first.GetProperty("imageUrl").GetString());
    }
}
