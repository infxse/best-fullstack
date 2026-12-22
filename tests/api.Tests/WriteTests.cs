using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using api.Dtos;

namespace api.Tests;

public class WriteTests : IAsyncLifetime
{
    private readonly ShopFactory _shop = new();
    private HttpClient _client = null!;

    public async Task InitializeAsync() => _client = await _shop.CreateAdminClientAsync();

    public Task DisposeAsync()
    {
        _shop.Dispose();
        return Task.CompletedTask;
    }

    private object NewProduct(string? slug = null) =>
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

    [Fact]
    public async Task Uploads_and_removes_an_image()
    {
        var file = new ByteArrayContent([1, 2, 3]);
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
        var file = new ByteArrayContent([1, 2, 3]);
        file.Headers.ContentType = new MediaTypeHeaderValue(type);
        using var form = new MultipartFormDataContent { { file, "file", "x" } };
        (await _client.PostAsync("/api/images/products/1", form)).EnsureSuccessStatusCode();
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
}
