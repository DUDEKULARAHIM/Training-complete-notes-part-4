
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseLibrary.Models
{
    public class CourseException : Exception
    {
        public CourseException(string errMsg) : base(errMsg)
        {
            
        }
    }
}
