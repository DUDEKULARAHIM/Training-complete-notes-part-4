export class Employee {
    empId;
    empName;
    salary;
    /*constructor() {
       this.empId = 0;
       this.empName = "";
       this.salary = 0;
    }*/
    constructor(eid, ename, sal) {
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
