using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum ReviewStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class Review
    {
        public int Id { get; set; }
        
        [Required]
        public int GuestId { get; set; }
        
        [Required]
        public int BookingId { get; set; }
        
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Comment { get; set; } = string.Empty;
        
        [Required]
        public ReviewStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ApprovedAt { get; set; }
        
        public int? ApprovedByUserId { get; set; }
        
        [StringLength(500)]
        public string? AdminResponse { get; set; }
        
        public DateTime? AdminResponseAt { get; set; }
        
        // Навигационные свойства
        public virtual User Guest { get; set; } = null!;
        public virtual Booking Booking { get; set; } = null!;
        public virtual User? ApprovedByUser { get; set; }
    }
}
