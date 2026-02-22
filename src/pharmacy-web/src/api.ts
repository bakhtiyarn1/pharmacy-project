const API_BASE = "http://localhost:5000/api";

export interface Product {
  id: string;
  name: string;
  description: string | null;
  price: number;
  stockQuantity: number;
}

export async function getProducts(): Promise<Product[]> {
  const response = await fetch(`${API_BASE}/products`);
  if (!response.ok) throw new Error(`Failed to fetch products: ${response.status}`);
  return response.json();
}

export async function createProduct(name: string, price: number): Promise<Product> {
  const response = await fetch(`${API_BASE}/products`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ name, price }),
  });
  if (!response.ok) throw new Error(`Failed to create product: ${response.status}`);
  return response.json();
}
