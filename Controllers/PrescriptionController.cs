using MedicalServicePlatform.DTOs.PrescriptionDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrescriptionController : ControllerBase
    {
        private readonly IPrescriptionService _service;

        public PrescriptionController(IPrescriptionService service)
        {
            _service = service;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.PrescriptionsGetAllAsync();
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
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.PrescriptionGetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Prescription not found"));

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
        public async Task<IActionResult> Create([FromBody] CreatePrescriptionDto dto)
        {
            try
            {
                var result = await _service.PrescriptionCreateAsync(dto);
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
        public async Task<IActionResult> Update(int id, [FromBody] PrescriptionDto dto)
        {
            try
            {
                var result = await _service.PrescriptionUpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Prescription not found"));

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
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.PrescriptionDeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Prescription not found"));

                return Ok(ApiResponseExtions.Succsess("Deleted successfully"));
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
        public async Task<IActionResult> GetByPatient(int patientId)
        {
            try
            {
                var result = await _service.GetPrescriptionsByPatientIdAsync(patientId);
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
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            try
            {
                var result = await _service.SearchPrescriptionsAsync(keyword);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}