using System.Security.Claims;
using MedicalServicePlatform.DTOs.UserDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _authService;

        public AuthController(IUserService authService)
        {
            _authService = authService;
        }

        // =========================
        // REGISTER
        // =========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            try
            {
                var result = await _authService.RegisterAsync(dto);

                if (!result)
                    return BadRequest(ApiResponseExtions.Fail("User already exists"));

                return Ok(ApiResponseExtions.Succsess("User registered successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("Register error: "));
            }
        }

        // =========================
        // LOGIN
        // =========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
        {
            try
            {
                var token = await _authService.LoginAsync(dto);

                if (string.IsNullOrEmpty(token))
                    return Unauthorized(ApiResponseExtions.Fail("Invalid credentials"));

                return Ok(ApiResponseExtions.Succsess(new { token }));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("Something went wrong"));
            }
        }
        // =========================
        // ME (Current User)
        // =========================

        [HttpGet("me")]
        public async Task<IActionResult> Me([FromQuery] int userId)
        {
            try
            {
                if (userId <= 0)
                    return BadRequest("userId is required");

                var user = await _authService.GetMeAsync(userId);

                if (user == null)
                    return NotFound("User not found");

                return Ok(user);
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("Server Error Occurde"));
            }
        }
    }

}
