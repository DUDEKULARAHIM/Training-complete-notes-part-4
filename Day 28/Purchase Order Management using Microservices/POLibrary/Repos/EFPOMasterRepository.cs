using System;
using System.Collections.Generic;
using System.Text;
using POLibrary.Models;
using Microsoft.EntityFrameworkCore;
namespace POLibrary.Repos
{
    public class EFPOMasterRepository : IPOMasterRepository
    {
        PODBContext context = new PODBContext();
        public async Task AddPOMasterAsync(POMaster master)
        {
            try
            {
                await context.POMasters.AddAsync(master);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
        public async Task DeletePOMasterAsync(string pono)
        {
            POMaster pom2del = await GetPOMasterAsync(pono);
            try
            {
                context.POMasters.Remove(pom2del);
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
        public async Task<List<POMaster>> GetAllPOMastersAsync()
        {
            List<POMaster> masters = await context.POMasters.ToListAsync();
            return masters;
        }
        public async Task<POMaster> GetPOMasterAsync(string pono)
        {
            try
            {
                POMaster master = await (from pom in context.POMasters where pom.PONo == pono select pom).FirstAsync();
                return master;
            }
            catch
            {
                throw new POException("No such P.O.No.");
            }
        }
        public async Task<List<POMaster>> GetPOMastersBySuplAsync(string sno)
        {
            List<POMaster> masters = await (from pom in context.POMasters where pom.SuplNo == sno select pom).ToListAsync();
            if (masters.Count != 0)
                return masters;
            else
                throw new POException("No POs for this supplier");
        }
        public async Task UpdatePOMasterAsync(string pono, POMaster master)
        {
            POMaster pom2edit = await GetPOMasterAsync(pono);
            try
            {
                pom2edit.PODate = master.PODate;
                pom2edit.SuplNo = master.SuplNo;
                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new POException(ex.Message);
            }
        }
    }

}
