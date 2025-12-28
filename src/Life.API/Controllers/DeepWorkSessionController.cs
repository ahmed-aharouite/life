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
    public class DeepWorkSessionController : ControllerBase
    {
        private readonly IDeepWorkSessionService _deepWorkSessionService;
        private readonly ILogger<DeepWorkSessionController> _logger;

        public DeepWorkSessionController(
            IDeepWorkSessionService deepWorkSessionService,
            ILogger<DeepWorkSessionController> logger)
        {
            _deepWorkSessionService = deepWorkSessionService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DeepWorkSessionDto>> GetSession(Guid id)
        {
            try
            {
                var result = await _deepWorkSessionService.GetSessionAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deep work session");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DeepWorkSessionDto>> CreateSession([FromBody] CreateDeepWorkSessionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _deepWorkSessionService.CreateSessionAsync(dto);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                if (result.Data == null)
                {
                    return StatusCode(500, "Created record data is null");
                }
                return CreatedAtAction(nameof(GetSession), new { id = result.Data.Id }, result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating deep work session");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DeepWorkSessionDto>> UpdateSession(Guid id, [FromBody] UpdateDeepWorkSessionDto dto)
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

                var result = await _deepWorkSessionService.UpdateSessionAsync(id, dto);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating deep work session");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost("{id}/end")]
        public async Task<IActionResult> EndSession(Guid id, [FromBody] EndSessionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _deepWorkSessionService.EndSessionAsync(id, dto);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending deep work session");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSession(Guid id)
        {
            try
            {
                var result = await _deepWorkSessionService.DeleteSessionAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting deep work session");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DeepWorkSessionDto>>> GetSessionsByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _deepWorkSessionService.GetSessionsByDateRangeAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deep work sessions by date range");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("incomplete")]
        public async Task<ActionResult<IEnumerable<DeepWorkSessionDto>>> GetIncompleteSessions()
        {
            try
            {
                var result = await _deepWorkSessionService.GetIncompleteSessionsAsync();
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving incomplete deep work sessions");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("analytics")]
        public async Task<ActionResult<DeepWorkSessionAnalyticsDto>> GetAnalytics(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _deepWorkSessionService.GetAnalyticsAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving deep work session analytics");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("optimal-flow")]
        public async Task<ActionResult<IEnumerable<DeepWorkSessionDto>>> GetOptimalFlowSessions()
        {
            try
            {
                var result = await _deepWorkSessionService.GetOptimalFlowSessionsAsync();
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving optimal flow sessions");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
