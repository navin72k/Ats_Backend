using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;

namespace ApplicationGate.DbContext
{
    public class CandidateDbContext: Microsoft.EntityFrameworkCore.DbContext
    {
        public CandidateDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<CandidateDbContext> options) : base(options)
        {
        }
        public DbSet<Candidate> candidates { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Candidate>(entiry =>
            {
                entiry.ToTable("CANDIDATE");
                entiry.HasKey(e => e.ID);
                entiry.Property(e => e.ID).ValueGeneratedOnAdd();
            });
        }
    }
}
