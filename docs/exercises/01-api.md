# Exercises: Phase 1 — .NET API

## Exercise 1.1: Add a New Endpoint

Add a `GET /api/products/count` endpoint that returns the total number of products.

**Steps:**
1. Open `ProductsController.cs`
2. Add a new method with `[HttpGet("count")]`
3. Use `await _db.Products.CountAsync()` to get the count
4. Return `Ok(new { count = ... })`
5. Test: `curl http://localhost:5000/api/products/count`

**Expected response:** `{"count":20}`

## Exercise 1.2: Add Price Statistics

Add a `GET /api/products/stats` endpoint that returns:
- Total number of products
- Average price
- Most expensive product name
- Cheapest product name

**Hints:**
- `_db.Products.AverageAsync(p => p.Price)`
- `_db.Products.MaxAsync(p => p.Price)`
- `_db.Products.OrderByDescending(p => p.Price).FirstAsync()`

## Exercise 1.3: Create a Brands Concept

Right now products don't have a "brand". Add one:

1. Add a `Brand` property (string) to the `Product` model
2. Add brand to seed data (Apple, Sony, Nike, etc.)
3. Add brand to the `ProductListDto` and `ProductDetailDto`
4. Update the Select() calls in the controller
5. Add a `?brand=sony` filter to `GetProducts()`

**Check:** `curl "http://localhost:5000/api/products?brand=Sony"` returns only Sony products.

## Exercise 1.4: Understand HTTP Methods

Using `curl`, test each cart operation:

```bash
# 1. Get empty cart
curl http://localhost:5000/api/cart

# 2. Add a product (what HTTP method? what goes in the body?)
curl -X POST http://localhost:5000/api/cart \
  -H "Content-Type: application/json" \
  -d '{"productId": 1, "quantity": 2}'

# 3. The response includes a cartId. Use it to get your cart:
curl -H "X-Cart-Id: YOUR_CART_ID" http://localhost:5000/api/cart

# 4. Update quantity
curl -X PUT http://localhost:5000/api/cart/1 \
  -H "Content-Type: application/json" \
  -H "X-Cart-Id: YOUR_CART_ID" \
  -d '{"quantity": 5}'

# 5. Remove from cart
curl -X DELETE http://localhost:5000/api/cart/1 \
  -H "X-Cart-Id: YOUR_CART_ID"
```

**Write down:** Which HTTP method is used for each CRUD operation? Why?

## Exercise 1.5: Add Input Validation

Currently, there's no limit on `pageSize`. Someone could request `?pageSize=10000`.

1. In `GetProducts()`, clamp `pageSize` to max 50
2. Clamp `page` to min 1
3. Return 400 if `minPrice > maxPrice`

**Test:** `curl "http://localhost:5000/api/products?pageSize=999"` should return at most 50 products.

## Exercise 1.6: Add a Review Endpoint

Create a `POST /api/products/{slug}/reviews` endpoint:

1. Create a `CreateReviewRequest` DTO: `Author`, `Content`, `Rating` (1-5)
2. Add a method in `ProductsController` with `[HttpPost("{slug}/reviews")]`
3. Validate: rating must be 1-5, content must not be empty
4. Create the review and save to DB
5. Recalculate the product's average rating and review count

**Test with curl:**
```bash
curl -X POST http://localhost:5000/api/products/nebula-pro-laptop/reviews \
  -H "Content-Type: application/json" \
  -d '{"author": "Test User", "content": "Great product!", "rating": 5}'
```

## Go Further

- Add an `OPTIONS` response to explain what the API can do
- Add response caching headers (`Cache-Control`)
- Create an `api.http` file for testing endpoints in VS Code (REST Client extension)
- Add Swagger/OpenAPI documentation
