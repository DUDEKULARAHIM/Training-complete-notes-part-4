import { Product } from '../models/Product.js';
import { IProductRepository } from './IProductRepository.js';

export class ProductRepository implements IProductRepository {
    products: Product[] = [];
    addProduct(product: Product): void {
        this.products.push(product);
    }
    updateProduct(pid: number, product: Product): void {
        let prod2edit = this.getProduct(pid);
        prod2edit.productName = product.productName;
        prod2edit.category = product.category;
        prod2edit.price = product.price;
    }
    deleteProduct(pid: number): void {
        let prod2del = this.getProduct(pid);
        let pos = this.products.indexOf(prod2del);
        this.products.splice(pos, 1);
    }
    getAllProducts(): Product[] {
        return this.products;
    }
    getProduct(pid: number): Product {
        let product!: Product;
        for(var i=0; i<this.products.length; i++) {
            if (this.products[i].productId == pid) {
                product = this.products[i];
                break;
            }
        }
        if (product) {
            return product;
        }
        else {
            throw new Error("No such product id");
        }
    }
    
}