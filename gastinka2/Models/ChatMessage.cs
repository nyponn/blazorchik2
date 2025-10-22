using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum MessageType
    {
        Text = 0,
        Image = 1,
        File = 2,
        System = 3
    }

    public class ChatMessage
    {
        public int Id { get; set; }
        
        [Required]
        public int SenderId { get; set; }
        
        public int? ReceiverId { get; set; }
        
        [Required]
        [StringLength(2000)]
        public string Content { get; set; } = string.Empty;
        
        [Required]
        public MessageType Type { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsRead { get; set; } = false;
        
        public DateTime? ReadAt { get; set; }
        
        [StringLength(500)]
        public string? AttachmentUrl { get; set; }
        
        // Навигационные свойства
        public virtual User Sender { get; set; } = null!;
        public virtual User? Receiver { get; set; }
    }
}
