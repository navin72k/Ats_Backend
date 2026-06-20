using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class JobPostingDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public JobPostingDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<JobPostingDbContext> options) : base(options)
        {

        }
        public DbSet<JobPosting> jobPostings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobPosting>(entity =>
            {
                entity.ToTable("JobPosting");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });
        }
    }
}
