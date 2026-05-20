export class Employee {
    empId: number;
    empName: string;
    salary: number;
/*constructor() {
   this.empId = 0;
   this.empName = "";
   this.salary = 0;
}*/
    constructor(eid: number, ename: string, sal: number) {
        this.empId = eid;
        this.empName = ename;
        this.salary = sal;
    }
    printDetails() {
        console.log("Emp Id: " + this.empId);
        console.log("Name: " + this.empName);
        console.log("Salary: " + this.salary);
    } 
}
