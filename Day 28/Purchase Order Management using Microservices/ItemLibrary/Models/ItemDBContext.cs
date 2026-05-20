using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ItemLibrary.Models
{
    public class ItemDBContext : DbContext
    {
        public ItemDBContext()
        {
        }
        public ItemDBContext(DbContextOptions<ItemDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Item> Items { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=LTIN719146\\SQLEXPRESS; database=ItemDB; integrated security=true; trust server certificate=true");
        }
    }
}
