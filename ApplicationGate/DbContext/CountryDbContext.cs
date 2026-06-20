using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class CountryDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public CountryDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<CountryDbContext> options) : base(options)
        {

        }
        public DbSet<Country> countries { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>(entity =>
            {
                entity.ToTable("COUNTRY");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id).ValueGeneratedOnAdd();
            });
        }
    }
}
