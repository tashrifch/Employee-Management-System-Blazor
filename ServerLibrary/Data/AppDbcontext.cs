using BaseLibrary.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace ServerLibrary.Data
{
    public class AppDbcontext(DbContextOptions<AppDbcontext> options) : DbContext(options)
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<GeneralDepartment> GeneralDepartments { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Branch> Branches { get; set; }

        public DbSet<Town> Towns { get; set; }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }

    }
} 
