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
    public class CbtJournalController : ControllerBase
    {
        private readonly ICbtJournalService _cbtJournalService;
        private readonly ILogger<CbtJournalController> _logger;

        public CbtJournalController(
            ICbtJournalService cbtJournalService,
            ILogger<CbtJournalController> logger)
        {
            _cbtJournalService = cbtJournalService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CbtJournalEntryDto>> GetEntry(Guid id)
        {
            try
            {
                var result = await _cbtJournalService.GetEntryAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving CBT journal entry");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<ActionResult<CbtJournalEntryDto>> CreateEntry([FromBody] CreateCbtJournalEntryDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _cbtJournalService.CreateEntryAsync(dto);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                if (result.Data == null)
                {
                    return StatusCode(500, "Created record data is null");
                }
                return CreatedAtAction(nameof(GetEntry), new { id = result.Data.Id }, result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating CBT journal entry");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CbtJournalEntryDto>> UpdateEntry(Guid id, [FromBody] UpdateCbtJournalEntryDto dto)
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

                var result = await _cbtJournalService.UpdateEntryAsync(id, dto);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating CBT journal entry");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEntry(Guid id)
        {
            try
            {
                var result = await _cbtJournalService.DeleteEntryAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting CBT journal entry");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date");
                }

                var result = await _cbtJournalService.GetEntriesByDateRangeAsync(startDate, endDate);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving CBT journal entries by date range");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("latest")]
        public async Task<ActionResult<IEnumerable<CbtJournalEntryDto>>> GetLatestEntries([FromQuery] int count = 10)
        {
            try
            {
                if (count <= 0 || count > 100)
                {
                    return BadRequest("Count must be between 1 and 100");
                }

                var result = await _cbtJournalService.GetLatestEntriesAsync(count);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest CBT journal entries");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpGet("by-distortion/{distortion}")]
        public async Task<ActionResult<IEnumerable<CbtJournalEntryDto>>> GetEntriesByDistortion(
            [FromRoute] Life.Domain.Psychology.CognitiveDistortion distortion)
        {
            try
            {
                var result = await _cbtJournalService.GetEntriesByDistortionAsync(distortion);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving CBT journal entries by distortion");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }
    }
}
