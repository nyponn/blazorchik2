using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;
using AutoMapper;

namespace gastinka2.Services
{
    public interface IServiceService
    {
        Task<IEnumerable<ServiceResponseDto>> GetServicesAsync();
        Task<ServiceResponseDto?> GetServiceByIdAsync(int id);
        Task<ServiceResponseDto> CreateServiceAsync(CreateServiceDto createServiceDto);
        Task<ServiceResponseDto?> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto);
        Task<bool> DeleteServiceAsync(int id);
        Task<IEnumerable<ServiceResponseDto>> GetServicesByTypeAsync(ServiceType type);
    }

    public class ServiceService : IServiceService
    {
        private readonly HotelDbContext _context;
        private readonly IMapper _mapper;

        public ServiceService(HotelDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ServiceResponseDto>> GetServicesAsync()
        {
            var services = await _context.Services
                .Where(s => s.IsActive)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ServiceResponseDto>>(services);
        }

        public async Task<ServiceResponseDto?> GetServiceByIdAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            return service != null && service.IsActive ? _mapper.Map<ServiceResponseDto>(service) : null;
        }

        public async Task<ServiceResponseDto> CreateServiceAsync(CreateServiceDto createServiceDto)
        {
            var service = _mapper.Map<Service>(createServiceDto);
            service.CreatedAt = DateTime.UtcNow;
            service.IsActive = true;

            _context.Services.Add(service);
            await _context.SaveChangesAsync();

            return _mapper.Map<ServiceResponseDto>(service);
        }

        public async Task<ServiceResponseDto?> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return null;

            _mapper.Map(updateServiceDto, service);
            await _context.SaveChangesAsync();

            return _mapper.Map<ServiceResponseDto>(service);
        }

        public async Task<bool> DeleteServiceAsync(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service == null) return false;

            service.IsActive = false;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<ServiceResponseDto>> GetServicesByTypeAsync(ServiceType type)
        {
            var services = await _context.Services
                .Where(s => s.Type == type && s.IsActive)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ServiceResponseDto>>(services);
        }
    }
}
