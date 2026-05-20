using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace CourseLibrary.Models
{
    public class CourseDBContext : DbContext
    {
        public CourseDBContext()
        {
        }
        public CourseDBContext(DbContextOptions<CourseDBContext> options) : base(options)
        {
        }
        public virtual DbSet<Course> Courses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"data source=LTIN719146\SQLEXPRESS; database=CourseDB; integrated security=true; trust server certificate=true");

        }
    }
}
