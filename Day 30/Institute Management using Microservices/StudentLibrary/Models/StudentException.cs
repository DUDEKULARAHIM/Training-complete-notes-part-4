using System;
using System.Collections.Generic;
using System.Text;

namespace StudentLibrary.Models
{
    public class StudentException : Exception
    {
        public StudentException(string errMsg) : base(errMsg)
        {
            
        }
    }
}
