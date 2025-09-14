using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using project.Models;
using static System.Net.Mime.MediaTypeNames;

namespace project.Data
{
    internal class CompanyDbContext1 : DbContext
    {
        public CompanyDbContext1() : base()
        {
        }

        public virtual DbSet<Department> Departments => Set<Department>();
        public virtual DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Projects> Projects => Set<Projects>();
        public DbSet<EmployeeProjects> EmployeeProjects => Set<EmployeeProjects>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=companyProject33.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //many to many
            modelBuilder.Entity<EmployeeProjects>()
                .HasKey(ep => new { ep.EmployeeId, ep.ProjectId });


            modelBuilder.Entity<EmployeeProjects>()
                .HasOne(ep => ep.Employee)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(ep => ep.EmployeeId);

            modelBuilder.Entity<EmployeeProjects>()
                .HasOne(ep => ep.Project)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(ep => ep.ProjectId);


            //one to many
            modelBuilder.Entity<Employee>()
                    .HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId)
                    .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Department>().ToTable("Departments");
            modelBuilder.Entity<Employee>().ToTable("Employees");
            modelBuilder.Entity<Projects>().ToTable("Projects");           
            modelBuilder.Entity<EmployeeProjects>().ToTable("EmployeeProjects");

            //date conversion --> to SQl lite file 
            modelBuilder.Entity<Projects>()
                .Property(p => p.StartDate)
                .HasConversion(v => v.ToString("yyyy-MM-dd"),v => DateOnly.Parse(v));

            modelBuilder.Entity<Projects>()
                .Property(x => x.EndDate) 
                .HasConversion(v => v.ToString("yyyy-MM-dd"), v => DateOnly.Parse(v));
            

            //auto increment
            modelBuilder.Entity<Projects>().HasKey(p => p.ProjectId);
            modelBuilder.Entity<Projects>()
                .Property(e => e.ProjectId)
                .ValueGeneratedOnAdd();


            modelBuilder.Entity<Employee>().HasKey(e => e.EmployeeId);
            modelBuilder.Entity<Employee>()
                .Property(e => e.EmployeeId)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Department>().HasKey(e => e.DepartmentId);
            modelBuilder.Entity<Department>()
                .Property(e => e.DepartmentId)
                .ValueGeneratedOnAdd();
        }
    }
}
