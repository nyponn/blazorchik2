using Microsoft.AspNetCore.Mvc;
using gastinka2.Services;
using gastinka2.Models.DTOs;

namespace gastinka2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly ILogger<AnalyticsController> _logger;

        public AnalyticsController(IAnalyticsService analyticsService, ILogger<AnalyticsController> logger)
        {
            _analyticsService = analyticsService;
            _logger = logger;
        }

        /// <summary>
        /// Получить аналитику за период
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<AnalyticsDto>> GetAnalytics(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.Today.AddMonths(-1);
                var end = endDate ?? DateTime.Today;

                if (start >= end)
                {
                    return BadRequest("Дата начала должна быть раньше даты окончания");
                }

                var analytics = await _analyticsService.GetAnalyticsAsync(start, end);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении аналитики");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить данные для дашборда
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            try
            {
                var dashboard = await _analyticsService.GetDashboardAsync();
                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении данных дашборда");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить месячную выручку за год
        /// </summary>
        [HttpGet("revenue/monthly")]
        public async Task<ActionResult<IEnumerable<MonthlyRevenue>>> GetMonthlyRevenue([FromQuery] int year)
        {
            try
            {
                var revenue = await _analyticsService.GetMonthlyRevenueAsync(year);
                return Ok(revenue);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении месячной выручки за {Year}", year);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить аналитику по типам номеров
        /// </summary>
        [HttpGet("rooms/types")]
        public async Task<ActionResult<IEnumerable<RoomTypeAnalytics>>> GetRoomTypeAnalytics(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.Today.AddMonths(-1);
                var end = endDate ?? DateTime.Today;

                if (start >= end)
                {
                    return BadRequest("Дата начала должна быть раньше даты окончания");
                }

                var analytics = await _analyticsService.GetRoomTypeAnalyticsAsync(start, end);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении аналитики по типам номеров");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить аналитику по услугам
        /// </summary>
        [HttpGet("services")]
        public async Task<ActionResult<IEnumerable<ServiceAnalytics>>> GetServiceAnalytics(
            [FromQuery] DateTime? startDate = null, 
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var start = startDate ?? DateTime.Today.AddMonths(-1);
                var end = endDate ?? DateTime.Today;

                if (start >= end)
                {
                    return BadRequest("Дата начала должна быть раньше даты окончания");
                }

                var analytics = await _analyticsService.GetServiceAnalyticsAsync(start, end);
                return Ok(analytics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении аналитики по услугам");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
    }
}
