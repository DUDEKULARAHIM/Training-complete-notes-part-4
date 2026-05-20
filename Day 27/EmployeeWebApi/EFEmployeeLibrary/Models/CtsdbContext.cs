using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EFEmployeeLibrary.Models;

public partial class CtsdbContext : DbContext
{
    public CtsdbContext()
    {
    }

    public CtsdbContext(DbContextOptions<CtsdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("data source=LTIN719146\\SQLEXPRESS; database=CTSDB; integrated security=true; trust server certificate=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpId).HasName("PK__Employee__AF2DBB998604CC89");

            entity.ToTable("Employee", tb =>
                {
                    tb.HasTrigger("Emp_Del_Trig");
                    tb.HasTrigger("Emp_Ins_Trig");
                    tb.HasTrigger("Emp_Upd_Trig");
                });

            entity.Property(e => e.EmpId).ValueGeneratedNever();
            entity.Property(e => e.EmpName)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Salary).HasColumnType("money");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
