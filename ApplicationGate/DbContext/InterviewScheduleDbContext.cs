using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class InterviewScheduleDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public InterviewScheduleDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<InterviewScheduleDbContext> options) : base(options)
        {
        }
        public DbSet<InterviewSchedule> interviewSchedules { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InterviewSchedule>(entity =>
            {
                entity.ToTable("InterviewSchedules");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });
        }
    }
}
