using System;
using System.Collections.Generic;
using System.Text;
using POLibrary.Models;
using Microsoft.EntityFrameworkCore;
namespace POLibrary.Repos
{
    public class EFPODetailRepository : IPODetailRepository
    {
        PODBContext context = new PODBContext();
        public async Task AddPODetailAsync(PODetail detail)
        {
            try
            {
                await context.PODetails.AddAsync(detail);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
        public async Task DeletePODetailAsync(string pono, string icode)
        {
            PODetail pod2del = await GetPODetailAsync(pono, icode);
            try
            {
                context.PODetails.Remove(pod2del);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
        public async Task<List<PODetail>> GetAllPODetailsAsync()
        {
            List<PODetail> details = await context.PODetails.ToListAsync();
            return details;
        }
        public async Task<PODetail> GetPODetailAsync(string pono, string icode)
        {
            try
            {
                PODetail detail = await (from pod in context.PODetails where pod.PONo == pono && pod.ItemCode == icode select pod).FirstAsync();
                return detail;
            }
            catch
            {
                throw new POException("There is no order with this P.O.No. and item code");
            }
        }
        public async Task<List<PODetail>> GetPODetailsByItemAsync(string icode)
        {
            List<PODetail> details = await (from pod in context.PODetails where pod.ItemCode == icode select pod).ToListAsync();
            if (details.Count != 0)
                return details;
            else
                throw new POException("No orders for this item");
        }
        public async Task<List<PODetail>> GetPODetailsByPOAsync(string pono)
        {
            List<PODetail> details = await (from pod in context.PODetails where pod.PONo == pono select pod).ToListAsync();
            if (details.Count != 0)
                return details;
            else
                throw new POException("No items in this order");
        }
        public async Task UpdatePODetailAsync(string pono, string icode, PODetail detail)
        {
            PODetail pod2edit = await GetPODetailAsync(pono, icode);
            try
            {
                pod2edit.Quantity = detail.Quantity;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
    }

}
