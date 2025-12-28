using System;
using System.Threading.Tasks;
using Life.Application.DTOs;
using Life.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Life.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SleepArchitectureController : ControllerBase
    {
        private readonly ISleepArchitectureService _sleepArchitectureService;
        private readonly ILogger<SleepArchitectureController> _logger;

        public SleepArchitectureController(
            ISleepArchitectureService sleepArchitectureService,
            ILogger<SleepArchitectureController> logger)
        {
            _sleepArchitectureService = sleepArchitectureService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SleepArchitectureDto>> GetSleep(Guid id)
        {
            try
            {
                var result = await _sleepArchitectureService.GetSleepAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sleep architecture");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<SleepArchitectureDto>> CreateSleep([FromBody] CreateSleepArchitectureDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _sleepArchitectureService.CreateSleepAsync(dto);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                if (result.Data == null)
                {
                    return StatusCode(500, "Created record data is null");
                }
                return CreatedAtAction(nameof(GetSleep), new { id = result.Data.Id }, result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sleep architecture");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SleepArchitectureDto>> UpdateSleep(Guid id, [FromBody] UpdateSleepArchitectureDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (dto.Id != id)
                {
                    return BadRequest("ID mismatch between route and body");
                }

                var result = await _sleepArchitectureService.UpdateSleepAsync(id, dto);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sleep architecture");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSleep(Guid id)
        {
            try
            {
                var result = await _sleepArchitectureService.DeleteSleepAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sleep architecture");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SleepArchitectureDto>>> GetSleepByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _sleepArchitectureService.GetSleepByDateRangeAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sleep architecture by date range");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("latest")]
        public async Task<ActionResult<SleepArchitectureDto>> GetLatestSleep()
        {
            try
            {
                var result = await _sleepArchitectureService.GetLatestSleepAsync();
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest sleep architecture");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("analytics")]
        public async Task<ActionResult<SleepAnalyticsDto>> GetAnalytics(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _sleepArchitectureService.GetSleepAnalyticsAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sleep analytics");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("best-recovery")]
        public async Task<ActionResult<IEnumerable<SleepArchitectureDto>>> GetBestRecoverySleeps([FromQuery] int count = 10)
        {
            try
            {
                if (count <= 0 || count > 100)
                {
                    return BadRequest("Count must be between 1 and 100");
                }

                var result = await _sleepArchitectureService.GetBestRecoverySleepsAsync(count);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving best recovery sleeps");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("efficiency")]
        public async Task<ActionResult<double>> GetAverageSleepEfficiency(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _sleepArchitectureService.GetAverageSleepEfficiencyAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving average sleep efficiency");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
