using MedicalServicePlatform.DTOs;
using MedicalServicePlatform.DTOs.Email;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        // =========================
        // SEND EMAIL
        // =========================
        [HttpPost("send")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> SendEmail([FromBody] SendEmailDto dto)
        {
            try
            {
                await _emailService.SendEmailAsync(
                    dto.To,
                    dto.Subject,
                    dto.Body
                );

                return Ok(
                    ApiResponseExtions.Succsess(
                        "Email sent successfully"
                    )
                );
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    ApiResponseExtions.Fail(ex.Message)
                );
            }
        }
    }
}