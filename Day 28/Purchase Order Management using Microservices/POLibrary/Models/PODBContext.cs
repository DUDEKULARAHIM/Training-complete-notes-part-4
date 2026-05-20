using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace POLibrary.Models
{
    public class PODBContext : DbContext
    {
        public PODBContext()
        {
        }
        public PODBContext(DbContextOptions<PODBContext> options) : base(options)
        {
        }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<Item> Items { get; set; }
        public virtual DbSet<POMaster> POMasters { get; set; }
        public virtual DbSet<PODetail> PODetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=LTIN719146\\SQLEXPRESS; database=PODB; integrated security=true; trust server certificate=true");
        }
    }
}
