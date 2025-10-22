using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum RoomType
    {
        Standard = 0,
        Deluxe = 1,
        Suite = 2,
        Presidential = 3
    }

    public enum RoomStatus
    {
        Available = 0,
        Occupied = 1,
        Maintenance = 2,
        Cleaning = 3,
        OutOfOrder = 4
    }

    public class Room
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(10)]
        public string Number { get; set; } = string.Empty;
        
        [Required]
        public RoomType Type { get; set; }
        
        [Required]
        public RoomStatus Status { get; set; }
        
        [Required]
        [Range(1, 10)]
        public int Capacity { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal PricePerNight { get; set; }
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        [StringLength(200)]
        public string? Amenities { get; set; }
        
        public bool HasBalcony { get; set; } = false;
        
        public bool HasSeaView { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastMaintenanceDate { get; set; }
        
        // Навигационные свойства
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public virtual ICollection<HotelTask> Tasks { get; set; } = new List<HotelTask>();
    }
}
