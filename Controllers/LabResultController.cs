
using MedicalServicePlatform.DTOs.LabResultDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/lab-results")]
    public class LabResultsController : ControllerBase
    {
        private readonly ILabResultService _labResultService;

        public LabResultsController(ILabResultService labResultService)
        {
            _labResultService = labResultService;
        }

        // =========================
        // GET BY TEST
        // =========================
        [HttpGet("test/{testId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByTest(int testId)
        {
            try
            {
                var result = await _labResultService.GetByTestIdAsync(testId);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // GET BY ID
        // =========================
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _labResultService.GetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Lab result not found"));

                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // CREATE
        // =========================
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateLabResultDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalid data"));

                var result = await _labResultService.CreateAsync(dto);

                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // UPDATE
        // =========================
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLabResultDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtions.Fail("Invalid data"));

                var result = await _labResultService.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Lab result not found"));

                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // DELETE
        // =========================
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _labResultService.DeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Lab result not found"));

                return NoContent();
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}