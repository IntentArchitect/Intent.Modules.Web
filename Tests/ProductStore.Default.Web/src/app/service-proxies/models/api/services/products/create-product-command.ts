export interface CreateProductCommand {
  name: string;
  description: string | null;
  sku: string;
  price: number;
  stockQuantity: number;
}
