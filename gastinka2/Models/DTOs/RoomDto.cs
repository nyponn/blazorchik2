using System.ComponentModel.DataAnnotations;

namespace gastinka2.Models.DTOs
{
    public class CreateRoomDto
    {
        [Required]
        [StringLength(10)]
        public string Number { get; set; } = string.Empty;
        
        [Required]
        public RoomType Type { get; set; }
        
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
    }

    public class UpdateRoomDto
    {
        public RoomType? Type { get; set; }
        public RoomStatus? Status { get; set; }
        public int? Capacity { get; set; }
        public decimal? PricePerNight { get; set; }
        public string? Description { get; set; }
        public string? Amenities { get; set; }
        public bool? HasBalcony { get; set; }
        public bool? HasSeaView { get; set; }
    }

    public class RoomResponseDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public RoomType Type { get; set; }
        public RoomStatus Status { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string? Description { get; set; }
        public string? Amenities { get; set; }
        public bool HasBalcony { get; set; }
        public bool HasSeaView { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastMaintenanceDate { get; set; }
    }

    public class RoomAvailabilityDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public RoomType Type { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsAvailable { get; set; }
        public DateTime? NextAvailableDate { get; set; }
    }
}
