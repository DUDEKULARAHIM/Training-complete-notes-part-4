using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SupplierLibrary.Models
{
    public class SupplierDBContext : DbContext
    {
        public SupplierDBContext()
        {
        }
        public SupplierDBContext(DbContextOptions<SupplierDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=LTIN719146\\SQLEXPRESS; database=SupplierDB; integrated security=true; trust server certificate=true");
        }
    }
}
