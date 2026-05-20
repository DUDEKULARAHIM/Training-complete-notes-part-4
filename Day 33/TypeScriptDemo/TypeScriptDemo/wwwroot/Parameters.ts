// Default parameter
function add(n1: number, n2: number, n3: number = 5): number {
    let res = n1 + n2 + n3;
    return res;
}
// Optional parameter
function addNumbers(n1: number, n2: number, n3?: number): number {
    let res: number;
    if (n3) {
        res = n1 + n2 + n3;
    }
    else {
        res = n1 + n2;
    }
    return res;
}
// Rest parameters (eqivalent to params in C#)
function printNames(...names: string[]) {
    for (var i = 0; i < names.length; i++) {
        console.log(names[i]);
    }
}

console.log(add(4, 2, 6))           // 12
console.log(add(4, 2))              // 11
console.log(addNumbers(4, 2));      // 6
console.log(addNumbers(4, 2, 6));   // 12
printNames("Ramesh", "Suresh");
printNames("Ramesh", "Devi", "Suresh");



