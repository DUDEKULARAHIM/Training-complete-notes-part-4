export class ProductRepository {
    products = [];
    addProduct(product) {
        this.products.push(product);
    }
    updateProduct(pid, product) {
        let prod2edit = this.getProduct(pid);
        prod2edit.productName = product.productName;
        prod2edit.category = product.category;
        prod2edit.price = product.price;
    }
    deleteProduct(pid) {
        let prod2del = this.getProduct(pid);
        let pos = this.products.indexOf(prod2del);
        this.products.splice(pos, 1);
    }
    getAllProducts() {
        return this.products;
    }
    getProduct(pid) {
        let product;
        for (var i = 0; i < this.products.length; i++) {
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
