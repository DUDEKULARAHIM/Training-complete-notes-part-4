import { Product } from './models/Product.js';
import { IProductRepository } from './repos/IProductRepository.js';
import { ProductRepository } from './repos/ProductRepository.js';
import * as readline from 'readline-sync';

var productRepo: IProductRepository = new ProductRepository();
function main() {
    while(true) {
        console.log("--------------------");
        console.log("--- Product Menu ---");
        console.log("--------------------");
        console.log("1. Add Product");
        console.log("2. View Product");
        console.log("3. View All Products");
        console.log("4. Update Product");
        console.log("5. Delete Product");
        console.log("6. Exit");
        let choice: number = parseInt(readline.question("Enter your choice: "));
        switch(choice) {
            case 1: addProduct(); break;
            case 2: viewProduct(); break;
            case 3: viewAllProducts(); break;
            case 4: updateProduct(); break;
            case 5: deleteProduct(); break;
            case 6: return;
        }
    }
}
function addProduct() {
    let product: Product = new Product(0, "", "", 0);
    product.productId = parseInt(readline.question("Enter product id: "));
    product.productName = readline.question("Enter product name: ");
    product.category = readline.question("Enter category: ");
    product.price = parseInt(readline.question("Enter price: "));
    productRepo.addProduct(product);
    console.log("New product added");
}
function viewProduct() {
    try {
        let pid: number = parseInt(readline.question("Enter product id to view: "));
        let product: Product = productRepo.getProduct(pid);
        console.log("Name: " + product.productName);
        console.log("Category: " + product.category);
        console.log("Price: " + product.price);
    }
    catch (error) {
        console.error(error);
    }
}
function viewAllProducts() {
    let products: Product[] = productRepo.getAllProducts();
    for(var i=0; i<products.length; i++) {
        let product: Product = products[i];
        console.log("Product ID: " + product.productId);
        console.log("Name: " + product.productName);
        console.log("Category: " + product.category);
        console.log("Price: " + product.price);
    }
}
function updateProduct() {
    try {
        let pid: number = parseInt(readline.question("Enter product id to update: "));
        let product: Product = productRepo.getProduct(pid);
        console.log("Name: " + product.productName);
        console.log("Category: " + product.category);
        console.log("Price: " + product.price);
        product.productName = readline.question("Enter the new name: ");
        product.category = readline.question("Enter the new category: ");
        product.price = parseInt(readline.question("Enter the new price: "));
        productRepo.updateProduct(pid, product);
        console.log("Product details updated");
    }
    catch (error) {
        console.error(error);
    }    
}
function deleteProduct() {
    try {
        let pid: number = parseInt(readline.question("Enter product id to delete: "));
        let product: Product = productRepo.getProduct(pid);
        console.log("Name: " + product.productName);
        console.log("Category: " + product.category);
        console.log("Price: " + product.price);
        let choice: string = readline.question("Are you sure to delete? ");
        if (choice == 'y') {
            productRepo.deleteProduct(pid);
            console.log("Product deleted");
        }
    }
    catch (error) {
        console.error(error);
    }
}

main()
