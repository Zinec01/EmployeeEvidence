using EmployeeEvidence.Server.Data;
using EmployeeEvidence.Server.Data.Entity;
using EmployeeEvidence.Server.Extensions;
using EmployeeEvidence.Server.Services.Abstractions;
using EmployeeEvidence.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;

namespace EmployeeEvidence.Server.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeeController : ControllerBase
    {
        private readonly ILogger<EmployeeController> _logger;
        private readonly IDbContextFactory<EmployeeDbContext> _dbContextFactory;
        private readonly IIPService _ipService;

        public EmployeeController(ILogger<EmployeeController> logger,
                                  IDbContextFactory<EmployeeDbContext> dbContextFactory,
                                  IIPService ipService)
        {
            _logger = logger;
            _dbContextFactory = dbContextFactory;
            _ipService = ipService;
        }

        [HttpGet]
        public async Task<ActionResult<List<EmployeeDto>>> GetAll()
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var employees = await dbContext.Employees.ToDto().ToListAsync();

            return Ok(employees);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EmployeeDto>> GetById(int id)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var employee = await dbContext.Employees.Include(x => x.Position)
                                                    .FirstOrDefaultAsync(x => x.ID == id);
            if (employee == null)
            {
                _logger.LogDebug($"Employee with ID = {id} was not found");
                return NotFound();
            }

            return Ok(employee.ToDto());
        }

        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> Add(EmployeeDto employeeDto)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var employee = new Employee
            {
                Name = employeeDto.Name,
                Surname = employeeDto.Surname,
                BirthDate = employeeDto.BirthDate,
                IPAddress = employeeDto.IPAddress
            };

            if (await dbContext.Employees.IsDuplicity(employee))
            {
                _logger.LogDebug($"An employee with the name '{employeeDto.FullName}' and birth date '{employeeDto.BirthDate.Date}' already exists");
                return Conflict("This employee already exists");
            }

            employee.Position = await dbContext.Positions.FindAsync(employeeDto.Position?.ID);
            employee.IPCountryCode = await _ipService.GetIPCountryCode(employeeDto.IPAddress);

            dbContext.Employees.Add(employee);

            await dbContext.SaveChangesAsync();

            return Ok(employee.ToDto());
        }

        [HttpPut]
        public async Task<ActionResult<EmployeeDto>> Update(EmployeeDto employeeDto)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var employee = await dbContext.Employees.FindAsync(employeeDto.ID);
            if (employee == null)
            {
                _logger.LogDebug($"Employee with ID = {employeeDto.ID} was not found");
                return NotFound();
            }

            employee.Name = employeeDto.Name;
            employee.Surname = employeeDto.Surname;
            employee.BirthDate = employeeDto.BirthDate;

            if (employee.IPAddress != employeeDto.IPAddress)
            {
                employee.IPAddress = employeeDto.IPAddress;

                var countryCode = await _ipService.GetIPCountryCode(employeeDto.IPAddress);
                employee.IPCountryCode = countryCode;
            }

            if (employee.Position?.ID != employeeDto.Position?.ID)
            {
                var position = await dbContext.Positions.FindAsync(employeeDto.Position?.ID);
                employee.Position = position;
            }

            dbContext.Employees.Update(employee);

            await dbContext.SaveChangesAsync();

            return Ok(employee.ToDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var employee = await dbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                _logger.LogDebug($"Employee with ID = {id} was not found");
                return NotFound();
            }

            dbContext.Employees.Remove(employee);

            await dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("json")]
        [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
        [DisableRequestSizeLimit]
        public async Task<ActionResult> ImportFromJson(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File not received or is empty");

            try
            {
                JsonNode? json;
                using (var stream = file.OpenReadStream())
                {
                    json = await JsonNode.ParseAsync(stream);
                }

                if (json == null)
                    return BadRequest("Invalid JSON file");
                if (json.Root["employees"] == null)
                    return BadRequest("Invalid JSON structure");

                using var dbContext = await _dbContextFactory.CreateDbContextAsync();

                foreach (var employeeNode in json.Root["employees"]!.AsArray())
                {
                    if (employeeNode == null) continue;

                    var name = employeeNode["Name"]?.GetValue<string>() ?? string.Empty;
                    var surname = employeeNode["Surname"]?.GetValue<string>() ?? string.Empty;
                    var birthDateStr = employeeNode["BirthDate"]?.GetValue<string>() ?? string.Empty;
                    var positionName = employeeNode["Position"]?.GetValue<string>() ?? string.Empty;
                    var ipAddress = employeeNode["IpAddress"]?.GetValue<string>() ?? string.Empty;

                    if (!DateTime.TryParse(birthDateStr, out var birthDate)) continue;

                    var employee = new Employee
                    {
                        Name = name,
                        Surname = surname,
                        BirthDate = birthDate,
                        IPAddress = ipAddress
                    };

                    if (await dbContext.Employees.IsDuplicity(employee))
                        continue;

                    employee.Position = await dbContext.Positions.FirstOrDefaultAsync(x => x.Name.ToLower() == positionName.ToLower());
                    employee.IPCountryCode = await _ipService.GetIPCountryCode(ipAddress);

                    dbContext.Employees.Add(employee);
                }

                await dbContext.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured while processing an employees JSON file");
                return Problem(detail: "An error occurred during file processing", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
