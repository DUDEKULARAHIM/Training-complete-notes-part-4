export class Product {
    private _productId: number;
    public get productId(): number {
        return this._productId;
    }
    public set productId(value: number) {
        this._productId = value;
    }
    private _productName: string;
    public get productName(): string {
        return this._productName;
    }
    public set productName(value: string) {
        this._productName = value;
    }
    private _category: string;
    public get category(): string {
        return this._category;
    }
    public set category(value: string) {
        this._category = value;
    }
    private _price: number;
    public get price(): number {
        return this._price;
    }
    public set price(value: number) {
        this._price = value;
    }
    constructor(pid: number, pname: string, cat: string, price: number) {
        this._productId = pid;
        this._productName = pname;
        this._category = cat;
        this._price = price;
    }
}
