declare var require: any;
var readline = require('readline-sync');

var namesarr: string[] = [];
do {
    var pname = readline.question("Enter a name: ");
    namesarr.push(pname);
    var choice = readline.question("Are there more names(y/n)? ");
} while (choice == 'y');

console.log("The names are...");
for (var i = 0; i < namesarr.length; i++) {
    console.log(namesarr[i]);
}
