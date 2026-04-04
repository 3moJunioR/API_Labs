using System.Collections.Generic;
using System.Reflection.Emit;
using WebApplication1.Controllers;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
namespace WebApplication1.Data
{
        public class ITIDbContext : DbContext
        {
            public ITIDbContext(DbContextOptions<ITIDbContext> options) : base(options) { }

            public virtual DbSet<Student> Students { get; set; }
            public virtual DbSet<Department> Departments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>().ToTable("Department").HasKey(d => d.Dept_Id);
            modelBuilder.Entity<Student>().ToTable("Student").HasKey(s => s.St_Id);

            //One-to-Many
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.Dept_Id);
            //superVisorSelfReference
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Supervisor)
                .WithMany()
                .HasForeignKey(s => s.St_super);

            modelBuilder.Entity<Student>()
                .ToTable(tb => tb.HasTrigger("aloaloalo"));
        }
        }
}
