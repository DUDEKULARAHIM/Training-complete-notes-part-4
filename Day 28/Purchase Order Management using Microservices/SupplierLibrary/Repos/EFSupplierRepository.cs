using System;
using System.Collections.Generic;
using System.Text;
using SupplierLibrary.Models;
using Microsoft.EntityFrameworkCore;
namespace SupplierLibrary.Repos
{
    public class EFSupplierRepository : ISupplierRepository
    {
        SupplierDBContext context = new SupplierDBContext();
        public async Task AddSupplierAsync(Supplier supplier)
        {
            try
            {
                await context.Suppliers.AddAsync(supplier);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new SupplierException(ex.Message);
            }
        }
        public async Task DeleteSupplierAsync(string sno)
        {
            Supplier supl2del = await GetSupplierAsync(sno);
            try
            {
                context.Suppliers.Remove(supl2del);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new SupplierException(ex.Message);
            }
        }
        public async Task<List<Supplier>> GetAllSuppliersAsync()
        {
            List<Supplier> suppliers = await context.Suppliers.ToListAsync();
            return suppliers;
        }
        public async Task<Supplier> GetSupplierAsync(string sno)
        {
            try
            {
                Supplier supplier = await (from supl in context.Suppliers where supl.SuplNo == sno select supl).FirstAsync();
                return supplier;
            }
            catch
            {
                throw new SupplierException("No such supplier no.");
            }
        }
        public async Task UpdateSupplierAsync(string sno, Supplier supplier)
        {
            Supplier sup2edit = await GetSupplierAsync(sno);
            try
            {
                sup2edit.SuplName = supplier.SuplName;
                sup2edit.SuplAddress = supplier.SuplAddress;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new SupplierException(ex.Message);
            }
        }
    }

}
