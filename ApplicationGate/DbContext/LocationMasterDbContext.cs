using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;
namespace ApplicationGate.DbContext
{
    public class LocationMasterDbContext:Microsoft.EntityFrameworkCore.DbContext
    {
        public LocationMasterDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<LocationMasterDbContext> options) : base(options)
        {

        }
        public DbSet<LocationMaster> locationMasters { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LocationMaster>(entity =>
            {
                entity.ToTable("LocationMaster");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id).ValueGeneratedOnAdd();
            });
        }
    }
}
