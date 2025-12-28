using Life.Application.DTOs;
using Life.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Life.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BiometricController : ControllerBase
    {
        private readonly IBiometricService _biometricService;
        private readonly ILogger<BiometricController> _logger;

        public BiometricController(
            IBiometricService biometricService,
            ILogger<BiometricController> logger)
        {
            _biometricService = biometricService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BiometricDto>> GetBiometric(Guid id)
        {
            try
            {
                var result = await _biometricService.GetBiometricAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return Ok(result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving biometric data");
                return StatusCode(500, "An error occurred while processing your request.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateBiometric([FromBody] CreateBiometricDto dto)
        {
            try
            {
                var result = await _biometricService.RecordBiometricAsync(dto);
                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }
                if (result.Data == null)
                {
                    return StatusCode(500, "Created record data is null");
                }
                return CreatedAtAction(
                    nameof(GetBiometric), 
                    new { id = result.Data.Id }, 
                    result.Data);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating biometric record");
                return StatusCode(500, "An error occurred while creating the record.");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBiometric(Guid id, [FromBody] UpdateBiometricDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest("ID in URL does not match ID in request body");
            }

            try
            {
                var result = await _biometricService.UpdateBiometricAsync(dto);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating biometric record");
                return StatusCode(500, "An error occurred while updating the record.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBiometric(Guid id)
        {
            try
            {
                var result = await _biometricService.DeleteBiometricAsync(id);
                if (!result.Success)
                {
                    return NotFound(result.Message);
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting biometric record");
                return StatusCode(500, "An error occurred while deleting the record.");
            }
        }
    }
}
