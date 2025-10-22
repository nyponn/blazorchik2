using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;
using AutoMapper;

namespace gastinka2.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewResponseDto>> GetReviewsAsync();
        Task<ReviewResponseDto?> GetReviewByIdAsync(int id);
        Task<IEnumerable<ReviewResponseDto>> GetReviewsByBookingIdAsync(int bookingId);
        Task<ReviewResponseDto> CreateReviewAsync(CreateReviewDto createReviewDto, int guestId);
        Task<ReviewResponseDto?> UpdateReviewAsync(int id, UpdateReviewDto updateReviewDto);
        Task<bool> ApproveReviewAsync(int id, int adminId);
        Task<bool> RejectReviewAsync(int id, int adminId);
        Task<bool> AddAdminResponseAsync(int id, string response, int adminId);
    }

    public class ReviewService : IReviewService
    {
        private readonly HotelDbContext _context;
        private readonly IMapper _mapper;

        public ReviewService(HotelDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsAsync()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Guest)
                .Include(r => r.Booking)
                .Where(r => r.Status == ReviewStatus.Approved)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
        }

        public async Task<ReviewResponseDto?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews
                .Include(r => r.Guest)
                .Include(r => r.Booking)
                .FirstOrDefaultAsync(r => r.Id == id);
            return review != null ? _mapper.Map<ReviewResponseDto>(review) : null;
        }

        public async Task<IEnumerable<ReviewResponseDto>> GetReviewsByBookingIdAsync(int bookingId)
        {
            var reviews = await _context.Reviews
                .Include(r => r.Guest)
                .Include(r => r.Booking)
                .Where(r => r.BookingId == bookingId)
                .ToListAsync();
            return _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
        }

        public async Task<ReviewResponseDto> CreateReviewAsync(CreateReviewDto createReviewDto, int guestId)
        {
            // Проверяем, что бронирование принадлежит гостю
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == createReviewDto.BookingId && b.GuestId == guestId);
            if (booking == null)
            {
                throw new InvalidOperationException("Бронирование не найдено или не принадлежит гостю");
            }

            // Проверяем, что гость уже выселился
            if (booking.Status != BookingStatus.CheckedOut)
            {
                throw new InvalidOperationException("Отзыв можно оставить только после выселения");
            }

            // Проверяем, что отзыв еще не оставлен
            var existingReview = await _context.Reviews.FirstOrDefaultAsync(r => r.BookingId == createReviewDto.BookingId);
            if (existingReview != null)
            {
                throw new InvalidOperationException("Отзыв для данного бронирования уже существует");
            }

            var review = _mapper.Map<Review>(createReviewDto);
            review.GuestId = guestId;
            review.Status = ReviewStatus.Pending;
            review.CreatedAt = DateTime.UtcNow;

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            return await GetReviewByIdAsync(review.Id) ?? throw new InvalidOperationException("Ошибка при создании отзыва");
        }

        public async Task<ReviewResponseDto?> UpdateReviewAsync(int id, UpdateReviewDto updateReviewDto)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return null;

            _mapper.Map(updateReviewDto, review);
            await _context.SaveChangesAsync();

            return await GetReviewByIdAsync(id);
        }

        public async Task<bool> ApproveReviewAsync(int id, int adminId)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            review.Status = ReviewStatus.Approved;
            review.ApprovedAt = DateTime.UtcNow;
            review.ApprovedByUserId = adminId;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectReviewAsync(int id, int adminId)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            review.Status = ReviewStatus.Rejected;
            review.ApprovedAt = DateTime.UtcNow;
            review.ApprovedByUserId = adminId;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AddAdminResponseAsync(int id, string response, int adminId)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;

            review.AdminResponse = response;
            review.AdminResponseAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
