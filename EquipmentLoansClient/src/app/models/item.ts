// Matches ItemDto on the server
export interface Item {
  itemId: number;
  name: string;
  serialNumber: string;
  categoryId: number;
  categoryName: string;
  purchaseDate: string;      // "2024-03-10"
  status: string;
  description: string | null;
}

// Matches ItemInputDto on the server (add / edit form)
export interface ItemInput {
  name: string;
  serialNumber: string;
  categoryId: number;
  purchaseDate: string;
  status: string;
  description: string | null;
}