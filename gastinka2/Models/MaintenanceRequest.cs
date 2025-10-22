using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum MaintenanceType
    {
        Preventive = 0,
        Corrective = 1,
        Emergency = 2,
        Upgrade = 3
    }

    public enum MaintenanceStatus
    {
        Requested = 0,
        Scheduled = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4
    }

    public class MaintenanceRequest
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public MaintenanceType Type { get; set; }
        
        [Required]
        public MaintenanceStatus Status { get; set; }
        
        public int? RoomId { get; set; }
        
        [StringLength(200)]
        public string? Location { get; set; }
        
        [Required]
        public int RequestedByUserId { get; set; }
        
        public int? AssignedToUserId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ScheduledDate { get; set; }
        
        public DateTime? CompletedAt { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? EstimatedCost { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? ActualCost { get; set; }
        
        // Навигационные свойства
        public virtual Room? Room { get; set; }
        public virtual User RequestedByUser { get; set; } = null!;
        public virtual User? AssignedToUser { get; set; }
    }
}
