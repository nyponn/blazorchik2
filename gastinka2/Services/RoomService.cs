using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;
using AutoMapper;

namespace gastinka2.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomResponseDto>> GetRoomsAsync();
        Task<RoomResponseDto?> GetRoomByIdAsync(int id);
        Task<IEnumerable<RoomAvailabilityDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut);
        Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto createRoomDto);
        Task<RoomResponseDto?> UpdateRoomAsync(int id, UpdateRoomDto updateRoomDto);
        Task<bool> DeleteRoomAsync(int id);
        Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
    }

    public class RoomService : IRoomService
    {
        private readonly HotelDbContext _context;
        private readonly IMapper _mapper;

        public RoomService(HotelDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<RoomResponseDto>> GetRoomsAsync()
        {
            var rooms = await _context.Rooms.ToListAsync();
            return _mapper.Map<IEnumerable<RoomResponseDto>>(rooms);
        }

        public async Task<RoomResponseDto?> GetRoomByIdAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            return room != null ? _mapper.Map<RoomResponseDto>(room) : null;
        }

        public async Task<IEnumerable<RoomAvailabilityDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            var rooms = await _context.Rooms
                .Where(r => r.Status == RoomStatus.Available)
                .ToListAsync();

            var availableRooms = new List<RoomAvailabilityDto>();

            foreach (var room in rooms)
            {
                var isAvailable = await IsRoomAvailableAsync(room.Id, checkIn, checkOut);
                var nextAvailableDate = await GetNextAvailableDateAsync(room.Id, checkIn);

                availableRooms.Add(new RoomAvailabilityDto
                {
                    RoomId = room.Id,
                    RoomNumber = room.Number,
                    Type = room.Type,
                    PricePerNight = room.PricePerNight,
                    IsAvailable = isAvailable,
                    NextAvailableDate = nextAvailableDate
                });
            }

            return availableRooms;
        }

        public async Task<RoomResponseDto> CreateRoomAsync(CreateRoomDto createRoomDto)
        {
            var room = _mapper.Map<Room>(createRoomDto);
            room.CreatedAt = DateTime.UtcNow;
            room.Status = RoomStatus.Available;

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return _mapper.Map<RoomResponseDto>(room);
        }

        public async Task<RoomResponseDto?> UpdateRoomAsync(int id, UpdateRoomDto updateRoomDto)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return null;

            _mapper.Map(updateRoomDto, room);
            await _context.SaveChangesAsync();

            return _mapper.Map<RoomResponseDto>(room);
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null) return false;

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            var conflictingBookings = await _context.Bookings
                .Where(b => b.RoomId == roomId &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.NoShow &&
                           ((b.CheckInDate <= checkIn && b.CheckOutDate > checkIn) ||
                            (b.CheckInDate < checkOut && b.CheckOutDate >= checkOut) ||
                            (b.CheckInDate >= checkIn && b.CheckOutDate <= checkOut)))
                .AnyAsync();

            return !conflictingBookings;
        }

        private async Task<DateTime?> GetNextAvailableDateAsync(int roomId, DateTime fromDate)
        {
            var nextBooking = await _context.Bookings
                .Where(b => b.RoomId == roomId &&
                           b.Status != BookingStatus.Cancelled &&
                           b.Status != BookingStatus.NoShow &&
                           b.CheckInDate > fromDate)
                .OrderBy(b => b.CheckInDate)
                .FirstOrDefaultAsync();

            return nextBooking?.CheckInDate;
        }
    }
}
