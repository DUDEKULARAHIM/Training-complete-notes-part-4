using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BatchLibrary.Models
{
    public class BatchDBContext : DbContext
    {
        public BatchDBContext()
        {
        }
        public BatchDBContext(DbContextOptions<BatchDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Batch> Batches { get; set; }
        public virtual DbSet<Course> Courses {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"data source=LTIN719146\SQLEXPRESS; database=BatchDB; integrated security=true; trust server certificate=true");
        }
    }
}
