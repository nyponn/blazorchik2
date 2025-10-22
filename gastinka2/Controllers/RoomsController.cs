using Microsoft.AspNetCore.Mvc;
using gastinka2.Services;
using gastinka2.Models.DTOs;

namespace gastinka2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;
        private readonly ILogger<RoomsController> _logger;

        public RoomsController(IRoomService roomService, ILogger<RoomsController> logger)
        {
            _roomService = roomService;
            _logger = logger;
        }

        /// <summary>
        /// Получить все номера
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomResponseDto>>> GetRooms()
        {
            try
            {
                var rooms = await _roomService.GetRoomsAsync();
                return Ok(rooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении номеров");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить номер по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomResponseDto>> GetRoom(int id)
        {
            try
            {
                var room = await _roomService.GetRoomByIdAsync(id);
                if (room == null)
                {
                    return NotFound($"Номер с ID {id} не найден");
                }
                return Ok(room);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении номера {RoomId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить доступные номера на указанные даты
        /// </summary>
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<RoomAvailabilityDto>>> GetAvailableRooms(
            [FromQuery] DateTime checkIn, 
            [FromQuery] DateTime checkOut)
        {
            try
            {
                if (checkIn >= checkOut)
                {
                    return BadRequest("Дата заезда должна быть раньше даты выезда");
                }

                if (checkIn < DateTime.Today)
                {
                    return BadRequest("Дата заезда не может быть в прошлом");
                }

                var availableRooms = await _roomService.GetAvailableRoomsAsync(checkIn, checkOut);
                return Ok(availableRooms);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении доступных номеров");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Создать новый номер
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<RoomResponseDto>> CreateRoom([FromBody] CreateRoomDto createRoomDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var room = await _roomService.CreateRoomAsync(createRoomDto);
                return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании номера");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Обновить номер
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<RoomResponseDto>> UpdateRoom(int id, [FromBody] UpdateRoomDto updateRoomDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var room = await _roomService.UpdateRoomAsync(id, updateRoomDto);
                if (room == null)
                {
                    return NotFound($"Номер с ID {id} не найден");
                }

                return Ok(room);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении номера {RoomId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Удалить номер
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteRoom(int id)
        {
            try
            {
                var result = await _roomService.DeleteRoomAsync(id);
                if (!result)
                {
                    return NotFound($"Номер с ID {id} не найден");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении номера {RoomId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
    }
}
