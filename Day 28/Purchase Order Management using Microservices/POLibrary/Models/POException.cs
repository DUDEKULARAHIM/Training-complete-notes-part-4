using System;
using System.Collections.Generic;
using System.Text;

namespace POLibrary.Models
{
    public class POException : Exception
    {
        public POException(string errMsg) : base(errMsg)
        {

        }
    }
}
