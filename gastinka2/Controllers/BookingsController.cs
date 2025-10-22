using Microsoft.AspNetCore.Mvc;
using gastinka2.Services;
using gastinka2.Models.DTOs;

namespace gastinka2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(IBookingService bookingService, ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        /// <summary>
        /// Получить все бронирования
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetBookings()
        {
            try
            {
                var bookings = await _bookingService.GetBookingsAsync();
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении бронирований");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить бронирование по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<BookingResponseDto>> GetBooking(int id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);
                if (booking == null)
                {
                    return NotFound($"Бронирование с ID {id} не найдено");
                }
                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении бронирования {BookingId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить бронирования гостя
        /// </summary>
        [HttpGet("guest/{guestId}")]
        public async Task<ActionResult<IEnumerable<BookingResponseDto>>> GetBookingsByGuest(int guestId)
        {
            try
            {
                var bookings = await _bookingService.GetBookingsByGuestIdAsync(guestId);
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении бронирований гостя {GuestId}", guestId);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Создать новое бронирование
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<BookingResponseDto>> CreateBooking([FromBody] CreateBookingDto createBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // В реальном приложении здесь должна быть аутентификация
                // Для демонстрации используем ID гостя = 1
                var guestId = 1;

                var booking = await _bookingService.CreateBookingAsync(createBookingDto, guestId);
                return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании бронирования");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Обновить бронирование
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<BookingResponseDto>> UpdateBooking(int id, [FromBody] UpdateBookingDto updateBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var booking = await _bookingService.UpdateBookingAsync(id, updateBookingDto);
                if (booking == null)
                {
                    return NotFound($"Бронирование с ID {id} не найдено");
                }

                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении бронирования {BookingId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Подтвердить бронирование (только для администраторов)
        /// </summary>
        [HttpPost("confirm")]
        public async Task<ActionResult<BookingResponseDto>> ConfirmBooking([FromBody] BookingConfirmationDto confirmationDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // В реальном приложении здесь должна быть проверка роли администратора
                var adminId = 1;

                var booking = await _bookingService.ConfirmBookingAsync(confirmationDto, adminId);
                if (booking == null)
                {
                    return NotFound($"Бронирование с ID {confirmationDto.BookingId} не найдено");
                }

                return Ok(booking);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при подтверждении бронирования");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Отменить бронирование
        /// </summary>
        [HttpPost("{id}/cancel")]
        public async Task<ActionResult> CancelBooking(int id)
        {
            try
            {
                var result = await _bookingService.CancelBookingAsync(id);
                if (!result)
                {
                    return NotFound($"Бронирование с ID {id} не найдено");
                }

                return Ok(new { message = "Бронирование успешно отменено" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отмене бронирования {BookingId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Заселение гостя
        /// </summary>
        [HttpPost("{id}/checkin")]
        public async Task<ActionResult> CheckIn(int id)
        {
            try
            {
                var result = await _bookingService.CheckInAsync(id);
                if (!result)
                {
                    return BadRequest("Невозможно выполнить заселение. Проверьте статус бронирования.");
                }

                return Ok(new { message = "Заселение успешно выполнено" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при заселении {BookingId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Выселение гостя
        /// </summary>
        [HttpPost("{id}/checkout")]
        public async Task<ActionResult> CheckOut(int id)
        {
            try
            {
                var result = await _bookingService.CheckOutAsync(id);
                if (!result)
                {
                    return BadRequest("Невозможно выполнить выселение. Проверьте статус бронирования.");
                }

                return Ok(new { message = "Выселение успешно выполнено" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при выселении {BookingId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Рассчитать стоимость бронирования
        /// </summary>
        [HttpPost("calculate-price")]
        public async Task<ActionResult<decimal>> CalculatePrice([FromBody] CreateBookingDto createBookingDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var totalPrice = await _bookingService.CalculateTotalPriceAsync(
                    createBookingDto.RoomId, 
                    createBookingDto.CheckInDate, 
                    createBookingDto.CheckOutDate, 
                    createBookingDto.ServiceIds);

                return Ok(new { totalPrice });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при расчете стоимости");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
    }
}
