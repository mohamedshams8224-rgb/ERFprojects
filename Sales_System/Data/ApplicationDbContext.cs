using Microsoft.EntityFrameworkCore;
using Sales_System.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sales_System.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public DbSet<Product> products { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<Store> stores { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;initial catalog = EF_Student_Systyem ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("EF");
        }
    }
}
