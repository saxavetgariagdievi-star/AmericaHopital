using MedicalServicePlatform.DTOs.MedicalRecordDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicalRecordController : ControllerBase
    {
        private readonly IMedicalRecordService _service;

        public MedicalRecordController(IMedicalRecordService service)
        {
            _service = service;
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
                var result = await _service.MedicalRecordsGetAllAsync();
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
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.MedicalRecordGetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Medical record not found"));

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
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateMedicalRecordDto dto)
        {
            try
            {
                var result = await _service.MedicalRecordCreateAsync(dto);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponseExtions.Fail(ex.Message));
            }
        }

        // =========================
        // UPDATE
        // =========================
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateMedicalRecordDto dto)
        {
            try
            {
                var result = await _service.MedicalRecordUpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Medical record not found"));

                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponseExtions.Fail(ex.Message));
            }
        }

        // =========================
        // DELETE
        // =========================
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.MedicalRecordDeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Medical record not found"));

                return Ok(ApiResponseExtions.Succsess("Deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // SOFT DELETE
        // =========================
        [HttpDelete("soft/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> SoftDelete(int id)
        {
            try
            {
                var result = await _service.SoftDeleteMedicalRecordAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Medical record not found"));

                return Ok(ApiResponseExtions.Succsess("Soft deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // BY PATIENT
        // =========================
        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            try
            {
                var result = await _service.GetMedicalRecordsByPatientIdAsync(patientId);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // SEARCH
        // =========================
        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            try
            {
                var result = await _service.SearchMedicalRecordsAsync(keyword);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}