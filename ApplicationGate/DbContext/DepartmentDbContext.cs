using ApplicationGate.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.DbContext
{
    public class DepartmentDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public DepartmentDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<DepartmentDbContext> options) : base(options)
        {

        }
        public DbSet<Department> DepartmentSet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>(entity =>
            {
                entity.ToTable("DEPARTMENT");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id).ValueGeneratedOnAdd();
            });
        }
    }
}
