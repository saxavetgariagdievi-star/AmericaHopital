using MedicalServicePlatform.DTOs.AppointmentDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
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
                var result = await _appointmentService.AppointmentGetAllAsync();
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
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _appointmentService.AppointmentGetById(id);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Appointment not found"));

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
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto dto)
        {
            try
            {
                var result = await _appointmentService.AppointmentCreateAsync(dto);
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDto dto)
        {
            try
            {
                var result = await _appointmentService.AppointmentUpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Appointment not found"));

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
                var result = await _appointmentService.AppointmentDeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Appointment not found"));

                return Ok(ApiResponseExtions.Succsess("Appointment deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}