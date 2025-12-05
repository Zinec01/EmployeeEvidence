using EmployeeEvidence.Server.Data.Entity;
using EmployeeEvidence.Shared.Dto;
using Riok.Mapperly.Abstractions;

namespace EmployeeEvidence.Server.Extensions
{
    [Mapper]
    public static partial class MapperExtensions
    {
        [MapperIgnoreTarget(nameof(EmployeeDto.FullName))]
        [MapperIgnoreTarget(nameof(EmployeeDto.PositionID))]
        public static partial EmployeeDto ToDto(this Employee employee);
        public static partial IQueryable<EmployeeDto> ToDto(this IQueryable<Employee> employees);

        public static partial PositionDto ToDto(this Position employee);
        public static partial IQueryable<PositionDto> ToDto(this IQueryable<Position> employees);
    }
}
