interface IShape {
    draw();
    erase();
}
class Circle2 implements IShape {
    draw() {
        console.log("Drawing a circle");
    }
    erase() {
        console.log("Erasing the circle");
    }
}
class Rectangle2 implements IShape {
    draw() {
        console.log("Drawing a rectangle");
    }
    erase() {
        console.log("Erasing the rectangle");
    }
} 
let shape2: IShape;
shape2 = new Circle();
shape2.draw();
shape2.erase();
shape2 = new Rectangle();
shape2.draw();
shape2.erase();
