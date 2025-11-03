using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace DAL.DataBase
{
    public class Context : IdentityDbContext<Employee>
    {
        public Context(DbContextOptions<Context> options) : base(options) 
        {
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=EmpDB;Trusted_Connection=True;MultipleActiveResultSets=true;Encrypt=True;TrustServerCertificate=True;");
        //}

        public DbSet<DAL.Entity.Employee> Employees { get; set; }
        public DbSet<DAL.Entity.Department> Departments { get; set; }
    }
}
