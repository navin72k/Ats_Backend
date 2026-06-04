using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class JobApplicationDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public JobApplicationDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<JobApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<JobApplication> jobApplications { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<JobApplication>(entity =>
            {
                entity.ToTable("JobApplications");
                entity.HasKey(e => e.JobApplicationId);
                entity.Property(e => e.JobApplicationId).ValueGeneratedOnAdd();
            });
        }
    }
}
