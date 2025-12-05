using EmployeeEvidence.Server.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeEvidence.Server.Extensions
{
    public static class DbSetExtensions
    {
        public static async Task<bool> IsDuplicity(this DbSet<Employee> employees, Employee employee)
        {
            return await employees.AnyAsync(x =>
                x.Name.ToLower() == employee.Name.ToLower() &&
                x.Surname.ToLower() == employee.Surname.ToLower() &&
                x.BirthDate.Date == employee.BirthDate.Date);
        }

        public static async Task<bool> IsDuplicity(this DbSet<Position> positions, Position position)
        {
            return await positions.AnyAsync(x => x.Name.ToLower() == position.Name.ToLower());
        }
    }
}
