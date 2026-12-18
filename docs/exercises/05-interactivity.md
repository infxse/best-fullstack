# Exercises: Phase 5 — Interactivity

## Exercise 5.1: Cart Persistence Bug

Currently the cart count in the navbar resets on page navigation. Fix it:

1. On every page load, check if `cartId` is in localStorage
2. If yes, fetch the cart from the API
3. Update the badge count

**Hint:** This already happens in Layout.astro — but only if `cartId` exists. Check the initial fetch logic.

## Exercise 5.2: Quantity Limits

Add guardrails to the cart:

1. Don't allow quantity below 1 (remove item instead)
2. Don't allow quantity above 10 (show a toast: "Maximum quantity reached")
3. Don't allow adding the same item if it's already at max quantity
4. Show the current quantity on the product card if the item is in the cart

## Exercise 5.3: Cart Animation

When an item is added to the cart:

1. Animate the product card image "flying" toward the cart icon
2. Use CSS transforms and absolute positioning
3. Hint: Clone the image, position it absolutely, animate translateX/Y to the cart icon position

## Exercise 5.4: Recently Viewed

Track which products the user has viewed:

1. On each product detail page load, save the product slug to localStorage
2. Keep the last 5 unique slugs
3. Create a "Recently Viewed" section at the bottom of product detail pages
4. Fetch those products from the API and display them

## Exercise 5.5: Wishlist (Frontend)

Add a wishlist toggle to product cards:

1. Add a heart icon button to each product card
2. Click toggles the product in a localStorage wishlist array
3. Filled heart = in wishlist, outline heart = not in wishlist
4. Create a `/wishlist` page that shows all wishlisted products
5. Persist across page reloads

## Exercise 5.6: Dark/Light Mode

Add a theme toggle:

1. Create a toggle button in the navbar
2. Define `:root` and `[data-theme="light"]` color schemes
3. Toggle `data-theme` attribute on `<html>`
4. Save preference in localStorage
5. Load preference on page load (before first paint to avoid flash)

## Go Further

- Add a "Compare Products" feature (select 2-3, show side by side)
- Implement undo for "Remove from Cart" (show undo toast for 5 seconds)
- Add product quick view (modal on the product listing page)
