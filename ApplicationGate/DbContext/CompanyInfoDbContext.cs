using ApplicationGate.Entities;
using BusinessModelLayer.EntityDto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace ApplicationGate.DbContext
{
    public class CompanyInfoDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public CompanyInfoDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<CompanyInfoDbContext> options) : base(options)
        {

        }
        public DbSet<CompanyInfo> companyInfos { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CompanyInfo>(entity =>
            {
                entity.ToTable("COMPANYINFO");
                entity.HasKey(e => e.ID);
                entity.Property(e => e.ID).ValueGeneratedOnAdd();
            });
        }
    }
}
