using System;
using System.Collections.Generic;
using System.Text;

namespace ItemLibrary.Models
{
    public class ItemException : Exception
    {
        public ItemException(string errMsg) : base(errMsg)
        {
            
        }
    }
}
