using System.ComponentModel.DataAnnotations;

namespace EmployeeEvidence.Server.Data.Entity
{
    public class Position
    {
        [Key]
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
