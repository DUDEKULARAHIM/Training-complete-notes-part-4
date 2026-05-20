using EFEmployeeLibrary.Models;
using EFEmployeeLibrary.Repos;
using Moq;

namespace EmployeeApiTestProject
{
    public class EmployeeApiUnitTest
    {
        Mock<IEmployeeRepository> mockObj = new Mock<IEmployeeRepository>(); 
        [Fact]
        public void GetAllTest()
        {
            List<Employee> employees = new List<Employee>() { 
                new Employee() {  EmpId=101, EmpName="Ramesh", Salary=35000},
                new Employee() {  EmpId=102, EmpName="Devi", Salary=37000},
                new Employee() {  EmpId=103, EmpName="Suresh", Salary=36000}
            };
            mockObj.Setup(emps => emps.GetAllEmployees()).Returns(employees);
            int expected = 3;
            int actual = employees.Count();
            Assert.Equal(expected, actual);
        }
    }
}
