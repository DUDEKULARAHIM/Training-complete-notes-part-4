using System;
using System.Collections.Generic;
using System.Text;
using SupplierLibrary.Models;

namespace SupplierLibrary.Repos
{
    public interface ISupplierRepository
    {
        Task AddSupplierAsync(Supplier supplier);
        Task UpdateSupplierAsync(string sno, Supplier supplier);
        Task DeleteSupplierAsync(string sno);
        Task<List<Supplier>> GetAllSuppliersAsync();
        Task<Supplier> GetSupplierAsync(string sno);
    }
}
