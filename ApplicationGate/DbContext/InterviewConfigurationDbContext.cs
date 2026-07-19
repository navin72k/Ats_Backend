using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class InterviewConfigurationDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public InterviewConfigurationDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<InterviewConfigurationDbContext> options): base(options) 
        { 
        }
        public DbSet<InterviewConfiguration> interviewConfigurations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InterviewConfiguration>(entity =>
            {
                entity.ToTable("InterviewConfiguration");
                entity.HasKey(e => e.InterviwId);
                entity.Property(e => e.InterviwId).ValueGeneratedOnAdd();
            });
        }
    }
}
