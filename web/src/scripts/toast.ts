export function toast(message: string, kind: 'success' | 'error' = 'success') {
  const container = document.getElementById('toast-container');
  if (!container) return;
  const element = document.createElement('div');
  element.className = `toast toast-${kind}`;
  element.setAttribute('role', 'status');
  element.textContent = message;
  container.appendChild(element);
  setTimeout(() => element.remove(), 2800);
}
