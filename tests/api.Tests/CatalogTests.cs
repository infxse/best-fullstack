using System.Net;
using api.Dtos;

namespace api.Tests;

public sealed class CatalogTests : IDisposable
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

    [Theory]
    [InlineData("?search=sample%20product%20ONE", 1)]
    [InlineData("?search=%25", 0)]
    [InlineData("?tag=new", 2)]
    [InlineData("?tag=ne", 0)]
    public async Task Search_ignores_case_and_tags_match_exactly(string query, int expected) =>
        Assert.Equal(expected, (await List(query)).TotalCount);

    [Theory]
    [InlineData("?pageSize=0", 1, 1)]
    [InlineData("?page=-3", 1, 12)]
    [InlineData("?pageSize=100000", 1, 100)]
    public async Task Clamps_paging(string query, int page, int pageSize)
    {
        var result = await List(query);
        Assert.Equal((page, pageSize), (result.Page, result.PageSize));
    }

    [Fact]
    public async Task Filters_by_several_ids()
    {
        var page = await List("?ids=1,3,5");
        Assert.Equal([1, 3, 5], page.Items.Select(p => p.Id).Order());
    }

    [Fact]
    public async Task List_includes_stock_count()
    {
        var page = await List("?ids=1");
        Assert.Equal(100, page.Items.Single().StockCount);
    }

    [Theory]
    [InlineData("?ids=2,9999", 1)]
    [InlineData("?ids=9999", 0)]
    [InlineData("?ids=abc,2,,x1", 1)]
    [InlineData("?ids=abc", 0)]
    [InlineData("?ids=", 6)]
    [InlineData("", 6)]
    public async Task Ignores_unknown_and_invalid_ids(string query, int expected) =>
        Assert.Equal(expected, (await List(query)).TotalCount);

    [Fact]
    public async Task Uses_at_most_100_ids()
    {
        var ids = string.Join(',', Enumerable.Range(1000, 100).Append(1));
        Assert.Equal(0, (await List($"?ids={ids}")).TotalCount);
    }
}
