using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models
{
    public enum ServiceType
    {
        Restaurant = 0,
        Spa = 1,
        Excursion = 2,
        Event = 3,
        Transportation = 4,
        Cleaning = 5,
        Maintenance = 6
    }

    public class Service
    {
        public int Id { get; set; }
        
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
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [StringLength(200)]
        public string? Location { get; set; }
        
        // Навигационные свойства
        public virtual ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
        public virtual ICollection<HotelTask> Tasks { get; set; } = new List<HotelTask>();
    }
}
