using ApplicationGate.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;


namespace ApplicationGate.DbContext
{
    public class ListItemDbContext: Microsoft.EntityFrameworkCore.DbContext
    {
        public ListItemDbContext(Microsoft.EntityFrameworkCore.DbContextOptions<ListItemDbContext> options) : base(options)
        {

        }
        public DbSet<ItemListTable> itemLists { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ItemListTable>(entity =>
            {
                entity.ToTable("ItemListTable");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
            });
        }
    }
}
