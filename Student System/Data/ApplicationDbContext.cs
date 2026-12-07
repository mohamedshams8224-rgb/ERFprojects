using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Student_System.Model;
namespace Student_System.Data
{
    internal class ApplicationDbContext:DbContext
    {
        public DbSet<Student> students { get; set; }
        public DbSet<Course> courses { get; set; }
        public DbSet<Resource> resources { get; set; }
        public DbSet<HomeWork> homeworks { get; set; }
        public DbSet<Student_Course> students_Courses { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.\\SQLEXPRESS;initial catalog =EF_Student_Systyem ;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("EF");
            //modelBuilder.Entity<Student_Course>()
            //    .HasKey(sc => new
            //    {
            //        sc.CourseId,
            //        sc.StudentId
            //    });


        }
    }

}
