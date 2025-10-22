using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models.DTOs
{
    public class CreateReviewDto
    {
        [Required]
        public int BookingId { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;
    }

    public class UpdateReviewDto
    {
        public ReviewStatus? Status { get; set; }
        
        [StringLength(500)]
        public string? AdminResponse { get; set; }
    }

    public class ReviewResponseDto
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public ReviewStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? AdminResponse { get; set; }
        public DateTime? AdminResponseAt { get; set; }
    }

    public class CreateChatMessageDto
    {
        public int? ReceiverId { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;
        
        public MessageType Type { get; set; } = MessageType.Text;
        
        [StringLength(500)]
        public string? AttachmentUrl { get; set; }
    }

    public class ChatMessageResponseDto
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public int? ReceiverId { get; set; }
        public string? ReceiverName { get; set; }
        public string Content { get; set; } = string.Empty;
        public MessageType Type { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public string? AttachmentUrl { get; set; }
    }

    public class CreateMaintenanceRequestDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        public MaintenanceType Type { get; set; }
        
        public int? RoomId { get; set; }
        
        [StringLength(200)]
        public string? Location { get; set; }
        
        public DateTime? ScheduledDate { get; set; }
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? EstimatedCost { get; set; }
    }

    public class UpdateMaintenanceRequestDto
    {
        public MaintenanceStatus? Status { get; set; }
        public int? AssignedToUserId { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
    }

    public class MaintenanceRequestResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public MaintenanceType Type { get; set; }
        public MaintenanceStatus Status { get; set; }
        public int? RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public string? Location { get; set; }
        public int RequestedByUserId { get; set; }
        public string RequestedByUserName { get; set; } = string.Empty;
        public int? AssignedToUserId { get; set; }
        public string? AssignedToUserName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ScheduledDate { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string? Notes { get; set; }
        public decimal? EstimatedCost { get; set; }
        public decimal? ActualCost { get; set; }
    }
}
