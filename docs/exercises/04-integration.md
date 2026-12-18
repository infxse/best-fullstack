# Exercises: Phase 4 — API Integration

## Exercise 4.1: Add a Loading State

The homepage currently shows nothing if the API is slow. Add a visual fallback:

1. In `index.astro`, if `products.length === 0`, show a grid of 6 "skeleton" cards
2. Create a `SkeletonCard.astro` component with the same dimensions as ProductCard
3. Use CSS animation (shimmer effect) to indicate loading
4. Hint: Use `@keyframes shimmer` from `global.css`

## Exercise 4.2: Add Error Display

When the API fails, show a friendly error instead of an empty page:

1. In `index.astro`, track whether the fetch threw an error
2. If error, show a styled error message: "Unable to load products. Is the API running?"
3. Add a "Retry" button that reloads the page

## Exercise 4.3: Type-Check the API Response

Currently `api.ts` trusts the API response blindly. Add runtime validation:

1. Create a `validateProduct(data: unknown): Product` function
2. Check that required fields exist and have correct types
3. Throw a descriptive error if validation fails
4. Use it in `getProduct()` before returning

## Exercise 4.4: Add Caching

Product data doesn't change often. Add a simple cache:

1. Create a `Map<string, { data: any, timestamp: number }>` cache
2. Before fetching, check if the data is in the cache and fresh (<60 seconds)
3. If cached, return it without fetching
4. If not, fetch, store in cache, and return

## Exercise 4.5: Search with Debounce

The current search redirects on form submit. Make it instant:

1. Add an event listener for `input` on the search box
2. As the user types, fetch `/api/products?search=...`
3. Show results in a dropdown below the search input
4. Add debouncing (wait 300ms after last keystroke before fetching)
5. Close the dropdown when clicking outside

## Go Further

- Add an API health indicator in the navbar (green dot = API up)
- Implement optimistic UI updates for cart operations
- Add request retry with exponential backoff
