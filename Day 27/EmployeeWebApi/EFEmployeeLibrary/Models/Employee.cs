using System;
using System.Collections.Generic;

namespace EFEmployeeLibrary.Models;

public partial class Employee
{
    public int EmpId { get; set; }

    public string EmpName { get; set; } = null!;

    public decimal Salary { get; set; }

    public int? DeptNo { get; set; }
}
