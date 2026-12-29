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
    public async Task<ActionResult<Cart>> UpdateQuantity(int productId, [FromBody] UpdateCartRequest request)
    {
        var notInCart = NotFound(new { message = "Item not in cart" });
        if (request.Quantity <= 0) return _carts.SetQuantity(CartId, productId, 0) is { } removed ? removed : notInCart;

        if (!_carts.Get(CartId).Items.Any(i => i.ProductId == productId)) return notInCart;

        // A sold-out or deleted product can only be removed.
        var product = await _db.Products.FindAsync(productId);
        if (product is null || !product.InStock || product.StockCount <= 0)
            return BadRequest(new { message = "Product out of stock" });

        return _carts.SetQuantity(CartId, productId, Math.Min(request.Quantity, product.StockCount))!;
    }

    [HttpDelete("{productId}")]
    public ActionResult<Cart> RemoveFromCart(int productId) =>
        _carts.SetQuantity(CartId, productId, 0) is { } cart
            ? cart
            : NotFound(new { message = "Item not in cart" });
}
