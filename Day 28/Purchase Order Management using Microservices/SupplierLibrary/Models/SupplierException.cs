using System;
using System.Collections.Generic;
using System.Text;

namespace SupplierLibrary.Models
{
    public class SupplierException : Exception
    {
        public SupplierException(string errMsg) : base(errMsg)
        {
            
        }
    }
}
