using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;
using AutoMapper;

namespace gastinka2.Services
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponseDto>> GetTasksAsync();
        Task<TaskResponseDto?> GetTaskByIdAsync(int id);
        Task<IEnumerable<TaskResponseDto>> GetTasksByUserIdAsync(int userId);
        Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);
        Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
        Task<bool> DeleteTaskAsync(int id);
        Task<bool> StartTaskAsync(int id);
        Task<bool> CompleteTaskAsync(int id);
    }

    public class TaskService : ITaskService
    {
        private readonly HotelDbContext _context;
        private readonly IMapper _mapper;

        public TaskService(HotelDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksAsync()
        {
            var tasks = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.Room)
                .Include(t => t.Service)
                .ToListAsync();
            return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        }

        public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.Room)
                .Include(t => t.Service)
                .FirstOrDefaultAsync(t => t.Id == id);
            return task != null ? _mapper.Map<TaskResponseDto>(task) : null;
        }

        public async Task<IEnumerable<TaskResponseDto>> GetTasksByUserIdAsync(int userId)
        {
            var tasks = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Include(t => t.Room)
                .Include(t => t.Service)
                .Where(t => t.AssignedToUserId == userId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<TaskResponseDto>>(tasks);
        }

        public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
        {
            var task = _mapper.Map<HotelTask>(createTaskDto);
            task.CreatedAt = DateTime.UtcNow;
            task.Status = HotelTaskStatus.Pending;
            // В реальном приложении здесь должен быть ID создателя задачи
            task.CreatedByUserId = 1;

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(task.Id) ?? throw new InvalidOperationException("Ошибка при создании задачи");
        }

        public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return null;

            _mapper.Map(updateTaskDto, task);
            await _context.SaveChangesAsync();

            return await GetTaskByIdAsync(id);
        }

        public async Task<bool> DeleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null) return false;

            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> StartTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null || task.Status != HotelTaskStatus.Pending) return false;

            task.Status = HotelTaskStatus.InProgress;
            task.StartedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CompleteTaskAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null || task.Status != HotelTaskStatus.InProgress) return false;

            task.Status = HotelTaskStatus.Completed;
            task.CompletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
