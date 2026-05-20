abstract class Shape {
    abstract draw();
    abstract erase();
    paint() {
        console.log("Painting the shape");
    }
}
class Circle extends Shape {
    draw() {
        console.log("Drawing a circle");
    }
    erase() {
        console.log("Erasing the circle");
    }
}
class Rectangle extends Shape {
    draw() {
        console.log("Drawing a rectangle");
    }
    erase() {
        console.log("Erasing the rectangle");
    }
}
let shape: Shape;
shape = new Rectangle();
shape.draw();
shape.paint();
shape.erase();
shape = new Circle();
shape.draw();
shape.paint();
shape.erase();
