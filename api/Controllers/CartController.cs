namespace api.Controllers;

using api.Data;
using api.Dtos;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ShopContext _db;
    private static readonly Dictionary<string, List<CartItem>> _carts = new();

    public CartController(ShopContext db) => _db = db;

    private string GetCartId()
    {
        var cartId = Request.Headers["X-Cart-Id"].FirstOrDefault();
        if (string.IsNullOrEmpty(cartId))
        {
            cartId = Guid.NewGuid().ToString();
        }
        if (!_carts.ContainsKey(cartId))
        {
            _carts[cartId] = [];
        }
        return cartId;
    }

    [HttpGet]
    public ActionResult GetCart()
    {
        var cartId = GetCartId();
        var items = _carts.GetValueOrDefault(cartId, []);
        var total = items.Sum(i => i.Price * i.Quantity);
        var count = items.Sum(i => i.Quantity);

        return Ok(new { cartId, items, total, count });
    }

    [HttpPost]
    public async Task<ActionResult> AddToCart([FromBody] AddToCartRequest request)
    {
        var product = await _db.Products.FindAsync(request.ProductId);
        if (product is null) return NotFound(new { message = "Product not found" });
        if (!product.InStock) return BadRequest(new { message = "Product out of stock" });

        var cartId = GetCartId();
        var cart = _carts[cartId];
        var existing = cart.FirstOrDefault(i => i.ProductId == request.ProductId);

        if (existing is not null)
        {
            existing.Quantity += request.Quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = request.Quantity
            });
        }

        var total = cart.Sum(i => i.Price * i.Quantity);
        var count = cart.Sum(i => i.Quantity);
        return Ok(new { cartId, items = cart, total, count });
    }

    [HttpPut("{productId}")]
    public ActionResult UpdateQuantity(int productId, [FromBody] UpdateCartRequest request)
    {
        var cartId = GetCartId();
        var cart = _carts[cartId];
        var item = cart.FirstOrDefault(i => i.ProductId == productId);

        if (item is null) return NotFound(new { message = "Item not in cart" });

        if (request.Quantity <= 0)
        {
            cart.Remove(item);
        }
        else
        {
            item.Quantity = request.Quantity;
        }

        var total = cart.Sum(i => i.Price * i.Quantity);
        var count = cart.Sum(i => i.Quantity);
        return Ok(new { cartId, items = cart, total, count });
    }

    [HttpDelete("{productId}")]
    public ActionResult RemoveFromCart(int productId)
    {
        var cartId = GetCartId();
        var cart = _carts[cartId];
        var item = cart.FirstOrDefault(i => i.ProductId == productId);

        if (item is null) return NotFound(new { message = "Item not in cart" });

        cart.Remove(item);

        var total = cart.Sum(i => i.Price * i.Quantity);
        var count = cart.Sum(i => i.Quantity);
        return Ok(new { cartId, items = cart, total, count });
    }
}
