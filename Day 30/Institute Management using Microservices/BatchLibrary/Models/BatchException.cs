using System;
using System.Collections.Generic;
using System.Text;

namespace BatchLibrary.Models
{
    public class BatchException : Exception
    {
        public BatchException(string errMsg) : base(errMsg)
        {
            
        }
    }
}
