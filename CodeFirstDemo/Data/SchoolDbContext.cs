using CodeFirstDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstDemo.Data
{
    public class SchoolDbContext : DbContext
    {

        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
            
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ClassCourse> ClassCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Class>().HasData(
                    new Class { Id = 1, Name = "NET25" },
                    new Class { Id = 2, Name = "NET24" }
                );

            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Aldor Besher", ClassId = 1, Email = "Aldor@gmail.com" },
                new Student { Id = 2, Name = "Pelle", ClassId = 2, Email = "Pelle@gmail.com" }
            );
        }
    }
}