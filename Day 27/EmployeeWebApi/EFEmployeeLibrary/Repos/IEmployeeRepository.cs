using System;
using EFEmployeeLibrary.Models;

namespace EFEmployeeLibrary.Repos;

public interface IEmployeeRepository
{
    void AddEmployee(Employee employee);
    void UpdateEmployee(int eid, Employee employee);
    void DeleteEmployee(int eid);
    List<Employee> GetAllEmployees();
    Employee GetEmployee(int eid);
}
