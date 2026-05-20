using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace StudentLibrary.Models
{
    public class StudentDBContext : DbContext
    {
        public StudentDBContext()
        {
        }
        public StudentDBContext(DbContextOptions<StudentDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Batch> Batches { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"data source=LTIN719146\SQLEXPRESS; database=StudentDB; integrated security=true; trust server certificate=true");
        }
    }
}
