using System;
using System.Collections.Generic;
using System.Text;
using POLibrary.Models;

namespace POLibrary.Repos
{
    public interface IPODetailRepository
    {
        Task AddPODetailAsync(PODetail detail);
        Task UpdatePODetailAsync(string pono, string icode, PODetail detail);
        Task DeletePODetailAsync(string pono, string icode);
        Task<List<PODetail>> GetAllPODetailsAsync();
        Task<PODetail> GetPODetailAsync(string pono, string icode);
        Task<List<PODetail>> GetPODetailsByPOAsync(string pono);
        Task<List<PODetail>> GetPODetailsByItemAsync(string icode);
    }
}
