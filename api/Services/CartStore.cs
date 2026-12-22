namespace api.Services;

using api.Models;

public record Cart(string CartId, List<CartItem> Items, decimal Total, int Count);

// shortcut: carts live in memory, never expire and are lost on restart; move them to the database before real traffic.
public class CartStore
{
    public const int MaxQuantity = 99;

    private readonly Dictionary<string, List<CartItem>> _carts = new();
    private readonly Lock _lock = new();

    public Cart Get(string cartId)
    {
        lock (_lock) return Snapshot(cartId);
    }

    public Cart Add(string cartId, Product product, int quantity)
    {
        lock (_lock)
        {
            if (!_carts.TryGetValue(cartId, out var items)) _carts[cartId] = items = [];
            var item = items.Find(i => i.ProductId == product.Id);
            if (item is null)
                items.Add(item = new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = 0
                });
            item.Quantity = Math.Min(item.Quantity + quantity, Math.Min(MaxQuantity, product.StockCount));
            return Snapshot(cartId);
        }
    }

    // A quantity of 0 or less removes the item. Null means the item is not in the cart.
    public Cart? SetQuantity(string cartId, int productId, int quantity)
    {
        lock (_lock)
        {
            if (!_carts.TryGetValue(cartId, out var items)) return null;
            var item = items.Find(i => i.ProductId == productId);
            if (item is null) return null;
            if (quantity <= 0) items.Remove(item);
            else item.Quantity = quantity;
            return Snapshot(cartId);
        }
    }

    private Cart Snapshot(string cartId)
    {
        // Copies, so serialization never reads an item that another request is changing.
        var items = _carts.GetValueOrDefault(cartId, []).Select(i => new CartItem
        {
            ProductId = i.ProductId,
            Name = i.Name,
            Price = i.Price,
            ImageUrl = i.ImageUrl,
            Quantity = i.Quantity
        }).ToList();
        return new Cart(cartId, items, items.Sum(i => i.Price * i.Quantity), items.Sum(i => i.Quantity));
    }
}
