using System.ComponentModel.DataAnnotations;

namespace EmployeeEvidence.Server.Data.Entity
{
    public class Employee
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public Position? Position { get; set; } = null;
        public string IPAddress { get; set; } = string.Empty;
        public string IPCountryCode { get; set; } = string.Empty;
    }
}
