export class Product {
    _productId;
    get productId() {
        return this._productId;
    }
    set productId(value) {
        this._productId = value;
    }
    _productName;
    get productName() {
        return this._productName;
    }
    set productName(value) {
        this._productName = value;
    }
    _category;
    get category() {
        return this._category;
    }
    set category(value) {
        this._category = value;
    }
    _price;
    get price() {
        return this._price;
    }
    set price(value) {
        this._price = value;
    }
    constructor(pid, pname, cat, price) {
        this._productId = pid;
        this._productName = pname;
        this._category = cat;
        this._price = price;
    }
}
