using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum HotelTaskStatus
    {
        Pending = 0,
        InProgress = 1,
        Completed = 2,
        Cancelled = 3
    }

    public enum TaskPriority
    {
        Low = 0,
        Medium = 1,
        High = 2,
        Critical = 3
    }

    public class HotelTask
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public HotelTaskStatus Status { get; set; }
        
        [Required]
        public TaskPriority Priority { get; set; }
        
        [Required]
        public int AssignedToUserId { get; set; }
        
        public int? RoomId { get; set; }
        
        public int? ServiceId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? DueDate { get; set; }
        
        public DateTime? StartedAt { get; set; }
        
        public DateTime? CompletedAt { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        public int? CreatedByUserId { get; set; }
        
        // Навигационные свойства
        public virtual User AssignedToUser { get; set; } = null!;
        public virtual Room? Room { get; set; }
        public virtual Service? Service { get; set; }
        public virtual User? CreatedByUser { get; set; }
    }
}
