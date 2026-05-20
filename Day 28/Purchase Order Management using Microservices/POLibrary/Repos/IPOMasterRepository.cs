using System;
using System.Collections.Generic;
using System.Text;
using POLibrary.Models;

namespace POLibrary.Repos
{
    public interface IPOMasterRepository
    {
        Task AddPOMasterAsync(POMaster master);
        Task UpdatePOMasterAsync(string pono, POMaster master);
        Task DeletePOMasterAsync(string pono);
        Task<List<POMaster>> GetAllPOMastersAsync();
        Task<POMaster> GetPOMasterAsync(string pono);
        Task<List<POMaster>> GetPOMastersBySuplAsync(string sno);
    }
}
