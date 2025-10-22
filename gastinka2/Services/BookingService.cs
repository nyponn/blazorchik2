using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;
using AutoMapper;

namespace gastinka2.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<BookingResponseDto>> GetBookingsAsync();
        Task<BookingResponseDto?> GetBookingByIdAsync(int id);
        Task<IEnumerable<BookingResponseDto>> GetBookingsByGuestIdAsync(int guestId);
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createBookingDto, int guestId);
        Task<BookingResponseDto?> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto);
        Task<BookingResponseDto?> ConfirmBookingAsync(BookingConfirmationDto confirmationDto, int adminId);
        Task<bool> CancelBookingAsync(int id);
        Task<bool> CheckInAsync(int id);
        Task<bool> CheckOutAsync(int id);
        Task<decimal> CalculateTotalPriceAsync(int roomId, DateTime checkIn, DateTime checkOut, List<int>? serviceIds = null);
    }

    public class BookingService : IBookingService
    {
        private readonly HotelDbContext _context;
        private readonly IMapper _mapper;
        private readonly IRoomService _roomService;

        public BookingService(HotelDbContext context, IMapper mapper, IRoomService roomService)
        {
            _context = context;
            _mapper = mapper;
            _roomService = roomService;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsAsync()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.Service)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingResponseDto>>(bookings);
        }

        public async Task<BookingResponseDto?> GetBookingByIdAsync(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == id);

            return booking != null ? _mapper.Map<BookingResponseDto>(booking) : null;
        }

        public async Task<IEnumerable<BookingResponseDto>> GetBookingsByGuestIdAsync(int guestId)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.Service)
                .Where(b => b.GuestId == guestId)
                .ToListAsync();

            return _mapper.Map<IEnumerable<BookingResponseDto>>(bookings);
        }

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto createBookingDto, int guestId)
        {
            // Проверяем доступность номера
            var isAvailable = await _roomService.IsRoomAvailableAsync(
                createBookingDto.RoomId, 
                createBookingDto.CheckInDate, 
                createBookingDto.CheckOutDate);

            if (!isAvailable)
            {
                throw new InvalidOperationException("Номер недоступен на указанные даты");
            }

            // Рассчитываем общую стоимость
            var totalPrice = await CalculateTotalPriceAsync(
                createBookingDto.RoomId, 
                createBookingDto.CheckInDate, 
                createBookingDto.CheckOutDate, 
                createBookingDto.ServiceIds);

            var booking = new Booking
            {
                GuestId = guestId,
                RoomId = createBookingDto.RoomId,
                CheckInDate = createBookingDto.CheckInDate,
                CheckOutDate = createBookingDto.CheckOutDate,
                Status = BookingStatus.Pending,
                NumberOfGuests = createBookingDto.NumberOfGuests,
                TotalPrice = totalPrice,
                SpecialRequests = createBookingDto.SpecialRequests,
                CreatedAt = DateTime.UtcNow
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // Добавляем дополнительные услуги
            if (createBookingDto.ServiceIds != null && createBookingDto.ServiceIds.Any())
            {
                await AddBookingServicesAsync(booking.Id, createBookingDto.ServiceIds, createBookingDto.CheckInDate);
            }

            return await GetBookingByIdAsync(booking.Id) ?? throw new InvalidOperationException("Ошибка при создании бронирования");
        }

        public async Task<BookingResponseDto?> UpdateBookingAsync(int id, UpdateBookingDto updateBookingDto)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return null;

            _mapper.Map(updateBookingDto, booking);
            await _context.SaveChangesAsync();

            return await GetBookingByIdAsync(id);
        }

        public async Task<BookingResponseDto?> ConfirmBookingAsync(BookingConfirmationDto confirmationDto, int adminId)
        {
            var booking = await _context.Bookings.FindAsync(confirmationDto.BookingId);
            if (booking == null) return null;

            booking.Status = BookingStatus.Confirmed;
            booking.ConfirmedAt = DateTime.UtcNow;
            booking.ConfirmedByAdminId = adminId;
            booking.RoomId = confirmationDto.RoomId;

            await _context.SaveChangesAsync();

            return await GetBookingByIdAsync(booking.Id);
        }

        public async Task<bool> CancelBookingAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return false;

            booking.Status = BookingStatus.Cancelled;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckInAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null || booking.Status != BookingStatus.Confirmed) return false;

            booking.Status = BookingStatus.CheckedIn;
            booking.CheckedInAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CheckOutAsync(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null || booking.Status != BookingStatus.CheckedIn) return false;

            booking.Status = BookingStatus.CheckedOut;
            booking.CheckedOutAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<decimal> CalculateTotalPriceAsync(int roomId, DateTime checkIn, DateTime checkOut, List<int>? serviceIds = null)
        {
            var room = await _context.Rooms.FindAsync(roomId);
            if (room == null) return 0;

            var nights = (checkOut - checkIn).Days;
            var roomPrice = room.PricePerNight * nights;

            var servicesPrice = 0m;
            if (serviceIds != null && serviceIds.Any())
            {
                var services = await _context.Services
                    .Where(s => serviceIds.Contains(s.Id))
                    .ToListAsync();

                servicesPrice = services.Sum(s => s.Price);
            }

            return roomPrice + servicesPrice;
        }

        private async System.Threading.Tasks.Task AddBookingServicesAsync(int bookingId, List<int> serviceIds, DateTime checkInDate)
        {
            var services = await _context.Services
                .Where(s => serviceIds.Contains(s.Id))
                .ToListAsync();

            foreach (var service in services)
            {
                var bookingService = new Models.BookingService
                {
                    BookingId = bookingId,
                    ServiceId = service.Id,
                    ScheduledDateTime = checkInDate.AddHours(1), // Примерное время
                    Quantity = 1,
                    TotalPrice = service.Price,
                    CreatedAt = DateTime.UtcNow
                };

                _context.BookingServices.Add(bookingService);
            }

            await _context.SaveChangesAsync();
        }
    }
}
