using System.Net;
using System.Net.Http.Json;
using api.Dtos;

namespace api.Tests;

public class CatalogTests : IDisposable
{
    private readonly ShopFactory _shop = new();
    private readonly HttpClient _client;

    public CatalogTests() => _client = _shop.CreateClient();
    public void Dispose() => _shop.Dispose();

    private async Task<PaginatedResult<ProductListDto>> List(string query = "") =>
        (await _client.GetFromJsonAsync<PaginatedResult<ProductListDto>>($"/api/products{query}"))!;

    [Fact]
    public async Task Lists_seeded_products()
    {
        var page = await List();
        Assert.Equal(6, page.TotalCount);
        Assert.Equal(6, page.Items.Count);
    }

    [Fact]
    public async Task Filters_and_sorts_by_price()
    {
        var page = await List("?minPrice=40&sort=price-asc");
        Assert.All(page.Items, p => Assert.True(p.Price >= 40));
        Assert.Equal(page.Items.Select(p => p.Price).Order(), page.Items.Select(p => p.Price));
    }

    [Fact]
    public async Task Returns_detail_and_404()
    {
        var detail = await _client.GetFromJsonAsync<ProductDetailDto>("/api/products/sample-product-one");
        Assert.Equal("Sample Product One", detail!.Name);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/products/nope")).StatusCode);
    }

    [Fact]
    public async Task Lists_categories_with_product_counts()
    {
        var categories = await _client.GetFromJsonAsync<List<CategoryDto>>("/api/categories");
        Assert.Equal(3, categories!.Count);
        Assert.Equal(6, categories.Sum(c => c.ProductCount));
    }
}
