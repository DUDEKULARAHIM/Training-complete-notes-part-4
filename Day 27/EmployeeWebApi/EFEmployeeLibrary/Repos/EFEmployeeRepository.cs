using System;
using System.Diagnostics.Contracts;
using EFEmployeeLibrary.Models;
namespace EFEmployeeLibrary.Repos;
public class EFEmployeeRepository : IEmployeeRepository {
    CtsdbContext context = new CtsdbContext();
    public void AddEmployee(Employee employee) {
        try {
            context.Employees.Add(employee);
            context.SaveChanges();
        }
        catch(Exception ex) {
            throw new EmployeeException(ex.Message);
        }
    }
    public void DeleteEmployee(int eid) {
        Employee emp2del = GetEmployee(eid);
        try {
            context.Employees.Remove(emp2del);
            context.SaveChanges();
        }
        catch(Exception ex) {
            throw new EmployeeException(ex.Message);
        }
    }
    public List<Employee> GetAllEmployees() {
        List<Employee> employees = context.Employees.ToList();
        return employees;
    }
    public Employee GetEmployee(int eid) {
        try {
            Employee employee = (from emp in context.Employees where emp.EmpId == eid select emp).First();
            return employee;
        }
        catch {
            throw new EmployeeException("No such emp id");
        }
    }
    public void UpdateEmployee(int eid, Employee employee) {
        Employee emp2edit = GetEmployee(eid);
        emp2edit.EmpName = employee.EmpName;
        emp2edit.Salary = employee.Salary;
        try {
            context.SaveChanges();
        }
        catch(Exception ex) {
            throw new EmployeeException(ex.Message);
        }
    }
}
