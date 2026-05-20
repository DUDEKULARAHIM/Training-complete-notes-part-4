using System;

namespace EFEmployeeLibrary.Models;

public class EmployeeException : Exception
{
    public EmployeeException(string errMsg) : base(errMsg)
    {
        
    }
}
