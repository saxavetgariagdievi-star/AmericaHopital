using MedicalServicePlatform.DTOs.DoctorDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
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
                var doctors = await _doctorService.DoctorGetAllAsync();
                return Ok(ApiResponseExtions.Succsess(doctors));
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
                var doctor = await _doctorService.DoctorGetById(id);

                if (doctor == null)
                    return NotFound(ApiResponseExtions.Fail("Doctor not found"));

                return Ok(ApiResponseExtions.Succsess(doctor));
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
        public async Task<IActionResult> Create([FromBody] CreateDoctorDto dto)
        {
            try
            {
                var result = await _doctorService.DoctorCreateAsync(dto);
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateDoctorDto dto)
        {
            try
            {
                var result = await _doctorService.DoctorUpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Doctor not found"));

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
                var result = await _doctorService.DoctorDeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Doctor not found"));

                return Ok(ApiResponseExtions.Succsess("Doctor deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }


        [HttpGet("search")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Search(
             [FromQuery] string? q,
             [FromQuery] int? departmentId,
             [FromQuery] int page = 1,
             [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _doctorService.DoctorSearchAsync(q, departmentId, page, pageSize);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        [HttpGet("Page")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetPage([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _doctorService.DoctorPagedAsync(page, pageSize);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {

                return StatusCode(500, ApiResponseExtions.Fail("Server Error"));
            }
        }
    }
}