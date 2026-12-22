// Link to the product list that keeps the current filters. A changed filter goes back to page 1.
export function productsUrl(current: URLSearchParams, changes: Record<string, string>): string {
  const params = new URLSearchParams(current);
  if (!('page' in changes)) params.delete('page');
  for (const [key, value] of Object.entries(changes)) {
    if (value) params.set(key, value);
    else params.delete(key);
  }
  const query = params.toString();
  return query ? `/products?${query}` : '/products';
}
