using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models.DTOs
{
    public class CreateServiceDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public ServiceType Type { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Required]
        [Range(1, int.MaxValue)]
        public int DurationMinutes { get; set; }
        
        [Required]
        [Range(1, 100)]
        public int MaxCapacity { get; set; }
        
        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class UpdateServiceDto
    {
        [StringLength(200)]
        public string? Name { get; set; }
        
        public ServiceType? Type { get; set; }
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        public decimal? Price { get; set; }
        
        public int? DurationMinutes { get; set; }
        
        public int? MaxCapacity { get; set; }
        
        public bool? IsActive { get; set; }
        
        [StringLength(200)]
        public string? Location { get; set; }
    }

    public class ServiceResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ServiceType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public int MaxCapacity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Location { get; set; }
    }

    public class CreateTaskDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public TaskPriority Priority { get; set; }
        
        [Required]
        public int AssignedToUserId { get; set; }
        
        public int? RoomId { get; set; }
        
        public int? ServiceId { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }

    public class UpdateTaskDto
    {
        [StringLength(200)]
        public string? Title { get; set; }
        
        [StringLength(1000)]
        public string? Description { get; set; }
        
        public HotelTaskStatus? Status { get; set; }
        
        public TaskPriority? Priority { get; set; }
        
        public int? AssignedToUserId { get; set; }
        
        public DateTime? DueDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
    }

    public class TaskResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public HotelTaskStatus Status { get; set; }
        public TaskPriority Priority { get; set; }
        public int AssignedToUserId { get; set; }
        public string AssignedToUserName { get; set; } = string.Empty;
        public int? RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public int? ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
    }
}
