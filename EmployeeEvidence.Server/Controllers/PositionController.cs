using EmployeeEvidence.Server.Data;
using EmployeeEvidence.Server.Data.Entity;
using EmployeeEvidence.Server.Extensions;
using EmployeeEvidence.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Nodes;

namespace EmployeeEvidence.Server.Controllers
{
    [ApiController]
    [Route("api/positions")]
    public class PositionController : ControllerBase
    {
        private readonly ILogger<PositionController> _logger;
        private readonly IDbContextFactory<EmployeeDbContext> _dbContextFactory;

        public PositionController(ILogger<PositionController> logger,
                                  IDbContextFactory<EmployeeDbContext> dbContextFactory)
        {
            _logger = logger;
            _dbContextFactory = dbContextFactory;
        }

        [HttpGet]
        public async Task<ActionResult<List<PositionDto>>> GetAll()
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var positions = await dbContext.Positions.ToDto().ToListAsync();

            return Ok(positions);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PositionDto>> GetById(int id)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var position = await dbContext.Positions.FindAsync(id);
            if (position == null)
            {
                _logger.LogDebug($"Position with ID = {id} was not found");
                return NotFound();
            }

            return Ok(position.ToDto());
        }

        [HttpPost]
        public async Task<ActionResult<PositionDto>> Add(PositionDto positionDto)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var position = new Position { Name = positionDto.Name };

            if (await dbContext.Positions.IsDuplicity(position))
            {
                _logger.LogDebug($"Position with name '{positionDto.Name}' already exists");
                return Conflict("This position already exists.");
            }

            dbContext.Positions.Add(position);

            await dbContext.SaveChangesAsync();

            return Ok(position.ToDto());
        }

        [HttpPut]
        public async Task<ActionResult<PositionDto>> Update(PositionDto positionDto)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var position = await dbContext.Positions.FindAsync(positionDto.ID);
            if (position == null)
            {
                _logger.LogDebug($"Position with ID = {positionDto.ID} was not found");
                return NotFound();
            }

            position.Name = positionDto.Name;

            dbContext.Positions.Update(position);

            await dbContext.SaveChangesAsync();

            return Ok(position.ToDto());
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            using var dbContext = await _dbContextFactory.CreateDbContextAsync();

            var position = await dbContext.Positions.FindAsync(id);
            if (position == null)
            {
                _logger.LogDebug($"Position with ID = {id} was not found");
                return NotFound();
            }

            dbContext.Positions.Remove(position);

            await dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("json")]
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
                if (json.Root["positions"] == null)
                    return BadRequest("Invalid JSON structure");

                using var dbContext = await _dbContextFactory.CreateDbContextAsync();

                foreach (var positionNode in json.Root["positions"]!.AsArray())
                {
                    if (positionNode == null) continue;

                    var name = positionNode.ToString();

                    var position = new Position { Name = name };

                    if (await dbContext.Positions.IsDuplicity(position))
                        continue;

                    dbContext.Positions.Add(position);
                }

                await dbContext.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured while processing a positions JSON file");
                return Problem(detail: "An error occurred during file processing", statusCode: StatusCodes.Status500InternalServerError);
            }
        }
    }
}
