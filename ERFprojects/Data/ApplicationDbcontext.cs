using ERFprojects.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;

namespace ERFprojects.Data
{
    internal class ApplicationDbcontext : DbContext
    {
        public DbSet<Department> Departments { get; set; }
        public DbSet<Employee> employees { get; set; } 
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // change column type
            modelBuilder.Entity<Employee>()
                .Property("Name")
                .HasMaxLength(100)
                .IsUnicode(false);

            //change table name
            modelBuilder.Entity<Employee>()
                .ToTable("Customers");



        }
    }
}
