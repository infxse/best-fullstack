using System.Net;
using api.Services;

namespace api.Tests;

public sealed class CartTests : IDisposable
{
    private readonly ShopFactory _shop = new();
    private readonly HttpClient _client;

    public CartTests()
    {
        _client = _shop.CreateClient();
        _client.DefaultRequestHeaders.Add("X-Cart-Id", Guid.NewGuid().ToString());
    }

    public void Dispose() => _shop.Dispose();

    private Task<HttpResponseMessage> Add(int quantity, int productId = 1) =>
        _client.PostAsJsonAsync("/api/cart", new { productId, quantity });

    private static async Task<Cart> Read(HttpResponseMessage response) =>
        (await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<Cart>())!;

    [Fact]
    public async Task Adds_updates_and_removes()
    {
        await Add(2);
        var cart = await Read(await Add(1));
        Assert.Equal((3, 89.97m), (cart.Count, cart.Total));

        cart = await Read(await _client.PutAsJsonAsync("/api/cart/1", new { quantity = 5 }));
        Assert.Equal(5, cart.Count);

        cart = await Read(await _client.DeleteAsync("/api/cart/1"));
        Assert.Empty(cart.Items);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]
    [InlineData(1000)]
    public async Task Rejects_impossible_quantities(int quantity) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await Add(quantity)).StatusCode);

    [Fact]
    public async Task Caps_the_total_quantity()
    {
        await Add(99);
        Assert.Equal(99, (await Read(await Add(99))).Count);
    }

    private async Task SetStock(int stockCount)
    {
        var admin = await _shop.CreateAdminClientAsync();
        (await admin.PutAsJsonAsync("/api/products/sample-product-one", new { stockCount })).EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Caps_an_updated_quantity_at_the_stock()
    {
        await SetStock(2);
        await Add(1);

        var cart = await Read(await _client.PutAsJsonAsync("/api/cart/1", new { quantity = 50 }));
        Assert.Equal(2, cart.Count);
    }

    [Fact]
    public async Task Sold_out_product_can_be_removed_but_not_raised()
    {
        await Add(1);
        await SetStock(0);

        Assert.Equal(HttpStatusCode.BadRequest, (await _client.PutAsJsonAsync("/api/cart/1", new { quantity = 2 })).StatusCode);
        var cart = await Read(await _client.PutAsJsonAsync("/api/cart/1", new { quantity = 0 }));
        Assert.Empty(cart.Items);
    }

    [Fact]
    public async Task Unknown_product_or_item_is_not_found()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await Add(1, 999)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync("/api/cart/1")).StatusCode);
    }
}
