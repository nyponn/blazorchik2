using Microsoft.AspNetCore.Mvc;
using gastinka2.Services;
using gastinka2.Models.DTOs;
using gastinka2.Models;

namespace gastinka2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        private readonly ILogger<ServicesController> _logger;

        public ServicesController(IServiceService serviceService, ILogger<ServicesController> logger)
        {
            _serviceService = serviceService;
            _logger = logger;
        }

        /// <summary>
        /// Получить все услуги
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetServices()
        {
            try
            {
                var services = await _serviceService.GetServicesAsync();
                return Ok(services);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении услуг");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить услугу по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceResponseDto>> GetService(int id)
        {
            try
            {
                var service = await _serviceService.GetServiceByIdAsync(id);
                if (service == null)
                {
                    return NotFound($"Услуга с ID {id} не найдена");
                }
                return Ok(service);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении услуги {ServiceId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Получить услуги по типу
        /// </summary>
        [HttpGet("type/{type}")]
        public async Task<ActionResult<IEnumerable<ServiceResponseDto>>> GetServicesByType(ServiceType type)
        {
            try
            {
                var services = await _serviceService.GetServicesByTypeAsync(type);
                return Ok(services);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении услуг по типу {ServiceType}", type);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Создать новую услугу
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ServiceResponseDto>> CreateService([FromBody] CreateServiceDto createServiceDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var service = await _serviceService.CreateServiceAsync(createServiceDto);
                return CreatedAtAction(nameof(GetService), new { id = service.Id }, service);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании услуги");
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Обновить услугу
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceResponseDto>> UpdateService(int id, [FromBody] UpdateServiceDto updateServiceDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var service = await _serviceService.UpdateServiceAsync(id, updateServiceDto);
                if (service == null)
                {
                    return NotFound($"Услуга с ID {id} не найдена");
                }

                return Ok(service);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении услуги {ServiceId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }

        /// <summary>
        /// Удалить услугу
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteService(int id)
        {
            try
            {
                var result = await _serviceService.DeleteServiceAsync(id);
                if (!result)
                {
                    return NotFound($"Услуга с ID {id} не найдена");
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении услуги {ServiceId}", id);
                return StatusCode(500, "Внутренняя ошибка сервера");
            }
        }
    }
}
