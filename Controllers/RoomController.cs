using MedicalServicePlatform.DTOs.RoomDtos;
using MedicalServicePlatform.Interfaces;
using MedicalServicePlatform.Response;
using Microsoft.AspNetCore.Mvc;

namespace MedicalServicePlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rooms = await _roomService.RoomGetAllAsync();
                return Ok(ApiResponseExtions.Succsess(rooms));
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
                var room = await _roomService.RoomGetByIdAsync(id);

                if (room == null)
                    return NotFound(ApiResponseExtions.Fail("Room not found"));

                return Ok(ApiResponseExtions.Succsess(room));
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
        public async Task<IActionResult> Create([FromBody] CreateRoomDto dto)
        {
            try
            {
                var result = await _roomService.RoomCreateAsync(dto);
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateRoomDto dto)
        {
            try
            {
                var result = await _roomService.RoomUpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponseExtions.Fail("Room not found"));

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
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _roomService.RoomDeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponseExtions.Fail("Room not found"));

                return Ok(ApiResponseExtions.Succsess("Room deleted successfully"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }

        // =========================
        // AVAILABLE ROOMS
        // =========================
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable()
        {
            try
            {
                var result = await _roomService.GetAvailableRoomsAsync();
                return Ok(ApiResponseExtions.Succsess(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtions.Fail("server error occurred"));
            }
        }
    }
}