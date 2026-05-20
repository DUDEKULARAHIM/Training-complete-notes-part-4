import { Employee } from "./Employee.js";

/*let emp: Employee = new Employee();
emp.empId = 101;
emp.empName = "Ramesh";
emp.salary = 35000;*/
let emp: Employee = new Employee(101, "Ramesh", 35000);
emp.printDetails();
