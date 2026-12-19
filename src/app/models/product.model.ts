// Полное представление товара в приложении.
export interface IProduct {
  id: number;
  name: string;
  description: string;
  price: number;
  category: ProductCategory;
  inStock: boolean;
  createdAt: Date;
}

// Допустимые категории товара.
export enum ProductCategory {
  Electronics = 'Electronics',
  Clothing = 'Clothing',
  Food = 'Food',
  Books = 'Books',
  Other = 'Other'
}

// Обязательные поля формы создания товара; id и дата назначаются сервисом.
export interface IProductCreateRequest {
  name: string;
  description: string;
  price: number;
  category: ProductCategory;
}

// Для обновления поля необязательны, чтобы менять только выбранные свойства.
export interface IProductUpdateRequest extends Partial<IProductCreateRequest> {
  id: number;
}
