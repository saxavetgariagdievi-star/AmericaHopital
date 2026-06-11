using MedicalServicePlatform.DTOs.PaymentDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Modules.PM;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [Route("api/payments")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Payment not found"));

                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Create(CreatePaymentDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                return Ok(ApiResponseExtions.Succsess(result, "Payment created"));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Update(int id, UpdatePaymentDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Payment not found"));

                return Ok(ApiResponseExtions.Succsess(result, "Payment updated"));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status501NotImplemented)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Payment not found"));

                return Ok(ApiResponseExtions.Succsess(true, "Payment deleted"));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        // 💡 EXTRA: payments by invoice
        [HttpGet("invoice/{invoiceId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByInvoice(int invoiceId)
        {
            try
            {
                var result = await _service.GetByInvoiceIdAsync(invoiceId);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        // 💡 EXTRA: total paid amount
        [HttpGet("invoice/{invoiceId}/total")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalPaid(int invoiceId)
        {
            try
            {
                var result = await _service.GetTotalPaidAsync(invoiceId);
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }

        // 💡 EXTRA: process payment
        [HttpPost("process")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Process(int invoiceId, decimal amount, PaymentMethod method)
        {
            try
            {
                var result = await _service.ProcessPaymentAsync(invoiceId, amount, method);

                if (!result)
                    return BadRequest(ApiResponseExtions.Fail("Payment failed"));

                return Ok(ApiResponseExtions.Succsess(true, "Payment processed"));
            }
            catch
            {
                return StatusCode(500,
                    ApiResponseExtions.Fail("Error occurred"));
            }
        }
    }
}