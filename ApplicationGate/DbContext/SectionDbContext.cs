using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class SectionDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public SectionDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<SectionDbContext> options): base(options) 
        {
        }
        public DbSet<Section> sections { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Section>(entity =>
            {
                entity.ToTable("SECTION");
                entity.HasKey(e =>e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });
        }
    }
}
