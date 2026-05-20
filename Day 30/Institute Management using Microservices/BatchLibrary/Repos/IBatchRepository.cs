using System;
using System.Collections.Generic;
using System.Text;
using BatchLibrary.Models;

namespace BatchLibrary.Repos
{
    public interface IBatchRepository
    {
        Task AddBatchAsync(Batch batch);
        Task UpdateBatchAsync(string bid, Batch batch);
        Task DeleteBatchAsync(string bid);
        Task<List<Batch>> GetAllBatchesAsync();
        Task<Batch> GetBatchAsync(string bid);
        Task<List<Batch>> GetBatchesByCourseAsync(string cid);
        Task AddCourseAsync(Course course);
    }
}
