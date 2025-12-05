using EmployeeEvidence.Server.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeEvidence.Server.Data
{
    public class EmployeeDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Position> Positions { get; set; }

        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options)
            : base(options)
        {
        }
    }
}
