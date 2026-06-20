using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class DesignationDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public DesignationDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<DesignationDbContext> options) : base(options)
        {

        }
        public DbSet<Designation> designations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Designation>(entity =>
            {
                entity.ToTable("DESIGNATION");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });
        }
    }
}
