namespace api.Controllers;

using api.Data;
using api.Dtos;
using api.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ShopContext _db;
    private readonly CartStore _carts;

    public CartController(ShopContext db, CartStore carts) => (_db, _carts) = (db, carts);

    // Only GUIDs are accepted as ids, so a client cannot store arbitrary keys.
    private string CartId => Guid.TryParse(Request.Headers["X-Cart-Id"].FirstOrDefault(), out var id)
        ? id.ToString()
        : Guid.NewGuid().ToString();

    [HttpGet]
    public ActionResult<Cart> GetCart() => _carts.Get(CartId);

    [HttpPost]
    public async Task<ActionResult<Cart>> AddToCart([FromBody] AddToCartRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId);
        if (product is null) return NotFound(new { message = "Product not found" });
        if (!product.InStock || product.StockCount <= 0) return BadRequest(new { message = "Product out of stock" });

        return _carts.Add(CartId, product, request.Quantity);
    }

    [HttpPut("{productId}")]
    public ActionResult<Cart> UpdateQuantity(int productId, [FromBody] UpdateCartRequest request) =>
        _carts.SetQuantity(CartId, productId, request.Quantity) is { } cart
            ? cart
            : NotFound(new { message = "Item not in cart" });

    [HttpDelete("{productId}")]
    public ActionResult<Cart> RemoveFromCart(int productId) =>
        _carts.SetQuantity(CartId, productId, 0) is { } cart
            ? cart
            : NotFound(new { message = "Item not in cart" });
}
