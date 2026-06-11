
using MedicalServicePlatform.DTOs.BadDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BedController : ControllerBase
    {
        private readonly IBedService _bedService;

        public BedController(IBedService bedService)
        {
            _bedService = bedService;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var beds = await _bedService.GetAllAsync();
                return Ok(ApiResponseExtions.Succsess(beds));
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var bed = await _bedService.GetByIdAsync(id);

                if (bed == null)
                    return NotFound(ApiResponseExtions.Fail("Bed not found"));

                return Ok(ApiResponseExtions.Succsess(bed));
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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Create([FromBody] CreateBedDto dto)
        {
            try
            {
                var result = await _bedService.CreateAsync(dto);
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBedDto dto)
        {
            try
            {
                var result = await _bedService.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Bed not found"));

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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _bedService.DeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Bed not found"));

                return Ok(ApiResponseExtions.Succsess("Bed deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // AVAILABLE BEDS
        // =========================
        [HttpGet("available")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetAvailable()
        {
            try
            {
                var result = await _bedService.GetAvailableBedsAsync();
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // ASSIGN PATIENT
        // =========================
        [HttpPost("assign")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Assign(int bedId, int patientId)
        {
            try
            {
                var result = await _bedService.AssignToPatientAsync(bedId, patientId);

                if (!result)
                    return BadRequest(ApiResponseExtions.Fail("Assignment failed"));

                return Ok(ApiResponseExtions.Succsess("Patient assigned to bed"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // RELEASE BED
        // =========================
        [HttpPost("release")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]

        public async Task<IActionResult> Release(int bedId)
        {
            try
            {
                var result = await _bedService.ReleaseAsync(bedId);

                if (!result)
                    return BadRequest(ApiResponseExtions.Fail("Release failed"));

                return Ok(ApiResponseExtions.Succsess("Bed released"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}