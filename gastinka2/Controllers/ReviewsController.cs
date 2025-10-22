using Microsoft.AspNetCore.Mvc;
using gastinka2.Services;
using gastinka2.Models.DTOs;

namespace gastinka2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly ILogger<ReviewsController> _logger;

        public ReviewsController(IReviewService reviewService, ILogger<ReviewsController> logger)
        {
            _reviewService = reviewService;
            _logger = logger;
        }

        /// <summary>
        /// Получить все одобренные отзывы
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviews()
        {
            try
            {
                var reviews = await _reviewService.GetReviewsAsync();
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении отзывов");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить отзыв по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewResponseDto>> GetReview(int id)
        {
            try
            {
                var review = await _reviewService.GetReviewByIdAsync(id);
                if (review == null)
                {
                    return NotFound($"Отзыв с ID {id} не найден");
                }
                return Ok(review);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении отзыва {ReviewId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить отзывы по бронированию
        /// </summary>
        [HttpGet("booking/{bookingId}")]
        public async Task<ActionResult<IEnumerable<ReviewResponseDto>>> GetReviewsByBooking(int bookingId)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByBookingIdAsync(bookingId);
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении отзывов по бронированию {BookingId}", bookingId);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Создать новый отзыв
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ReviewResponseDto>> CreateReview([FromBody] CreateReviewDto createReviewDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                // В реальном приложении здесь должна быть аутентификация
                var guestId = 1;

                var review = await _reviewService.CreateReviewAsync(createReviewDto, guestId);
                return CreatedAtAction(nameof(GetReview), new { id = review.Id }, review);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании отзыва");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Обновить отзыв
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ReviewResponseDto>> UpdateReview(int id, [FromBody] UpdateReviewDto updateReviewDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var review = await _reviewService.UpdateReviewAsync(id, updateReviewDto);
                if (review == null)
                {
                    return NotFound($"Отзыв с ID {id} не найден");
                }

                return Ok(review);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении отзыва {ReviewId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Одобрить отзыв (только для администраторов)
        /// </summary>
        [HttpPost("{id}/approve")]
        public async Task<ActionResult> ApproveReview(int id)
        {
            try
            {
                // В реальном приложении здесь должна быть проверка роли администратора
                var adminId = 1;

                var result = await _reviewService.ApproveReviewAsync(id, adminId);
                if (!result)
                {
                    return NotFound($"Отзыв с ID {id} не найден");
                }

                return Ok(new { message = "Отзыв успешно одобрен" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при одобрении отзыва {ReviewId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Отклонить отзыв (только для администраторов)
        /// </summary>
        [HttpPost("{id}/reject")]
        public async Task<ActionResult> RejectReview(int id)
        {
            try
            {
                // В реальном приложении здесь должна быть проверка роли администратора
                var adminId = 1;

                var result = await _reviewService.RejectReviewAsync(id, adminId);
                if (!result)
                {
                    return NotFound($"Отзыв с ID {id} не найден");
                }

                return Ok(new { message = "Отзыв успешно отклонен" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при отклонении отзыва {ReviewId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Добавить ответ администратора к отзыву
        /// </summary>
        [HttpPost("{id}/response")]
        public async Task<ActionResult> AddAdminResponse(int id, [FromBody] string response)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(response))
                {
                    return BadRequest("Ответ не может быть пустым");
                }

                // В реальном приложении здесь должна быть проверка роли администратора
                var adminId = 1;

                var result = await _reviewService.AddAdminResponseAsync(id, response, adminId);
                if (!result)
                {
                    return NotFound($"Отзыв с ID {id} не найден");
                }

                return Ok(new { message = "Ответ администратора успешно добавлен" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при добавлении ответа администратора к отзыву {ReviewId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
    }
}
