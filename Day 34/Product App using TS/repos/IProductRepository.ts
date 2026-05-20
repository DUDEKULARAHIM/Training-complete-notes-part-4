import { Product } from '../models/Product.js';

export interface IProductRepository {
    addProduct(product: Product): void;
    updateProduct(pid: number, product: Product): void;
    deleteProduct(pid: number): void;
    getAllProducts(): Product[];
    getProduct(pid: number): Product;
}
