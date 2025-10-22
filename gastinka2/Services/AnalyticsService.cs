using Microsoft.EntityFrameworkCore;
using gastinka2.Data;
using gastinka2.Models;
using gastinka2.Models.DTOs;

namespace gastinka2.Services
{
    public interface IAnalyticsService
    {
        Task<AnalyticsDto> GetAnalyticsAsync(DateTime startDate, DateTime endDate);
        Task<DashboardDto> GetDashboardAsync();
        Task<IEnumerable<MonthlyRevenue>> GetMonthlyRevenueAsync(int year);
        Task<IEnumerable<RoomTypeAnalytics>> GetRoomTypeAnalyticsAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<ServiceAnalytics>> GetServiceAnalyticsAsync(DateTime startDate, DateTime endDate);
    }

    public class AnalyticsService : IAnalyticsService
    {
        private readonly HotelDbContext _context;

        public AnalyticsService(HotelDbContext context)
        {
            _context = context;
        }

        public async Task<AnalyticsDto> GetAnalyticsAsync(DateTime startDate, DateTime endDate)
        {
            var bookings = await _context.Bookings
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                .ThenInclude(bs => bs.Service)
                .Where(b => b.CheckInDate >= startDate && b.CheckInDate <= endDate)
                .ToListAsync();

            var totalBookings = bookings.Count;
            var totalGuests = bookings.Sum(b => b.NumberOfGuests);
            var totalRevenue = bookings.Sum(b => b.TotalPrice);
            var averageBookingValue = totalBookings > 0 ? totalRevenue / totalBookings : 0;
            var averageStayDuration = bookings.Any() ? bookings.Average(b => (b.CheckOutDate - b.CheckInDate).TotalDays) : 0;

            // Расчет загруженности
            var totalRoomNights = await CalculateTotalRoomNightsAsync(startDate, endDate);
            var occupiedRoomNights = bookings.Sum(b => (b.CheckOutDate - b.CheckInDate).Days);
            var occupancyRate = totalRoomNights > 0 ? (double)occupiedRoomNights / totalRoomNights * 100 : 0;

            var roomTypeAnalytics = await GetRoomTypeAnalyticsAsync(startDate, endDate);
            var serviceAnalytics = await GetServiceAnalyticsAsync(startDate, endDate);
            var monthlyRevenue = await GetMonthlyRevenueAsync(startDate.Year);

            return new AnalyticsDto
            {
                StartDate = startDate,
                EndDate = endDate,
                TotalBookings = totalBookings,
                TotalGuests = totalGuests,
                TotalRevenue = totalRevenue,
                AverageBookingValue = averageBookingValue,
                AverageStayDuration = averageStayDuration,
                OccupancyRate = occupancyRate,
                RoomTypeAnalytics = roomTypeAnalytics.ToList(),
                ServiceAnalytics = serviceAnalytics.ToList(),
                MonthlyRevenue = monthlyRevenue.ToList()
            };
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var today = DateTime.Today;
            var startOfMonth = new DateTime(today.Year, today.Month, 1);

            var totalRooms = await _context.Rooms.CountAsync();
            var availableRooms = await _context.Rooms.CountAsync(r => r.Status == RoomStatus.Available);
            var occupiedRooms = await _context.Rooms.CountAsync(r => r.Status == RoomStatus.Occupied);
            var maintenanceRooms = await _context.Rooms.CountAsync(r => r.Status == RoomStatus.Maintenance);

            var todayCheckIns = await _context.Bookings.CountAsync(b => b.CheckInDate.Date == today);
            var todayCheckOuts = await _context.Bookings.CountAsync(b => b.CheckOutDate.Date == today);
            var pendingBookings = await _context.Bookings.CountAsync(b => b.Status == BookingStatus.Pending);
            var pendingTasks = await _context.Tasks.CountAsync(t => t.Status == HotelTaskStatus.Pending);
            var pendingMaintenanceRequests = await _context.MaintenanceRequests.CountAsync(m => m.Status == MaintenanceStatus.Requested);

            var todayRevenue = await _context.Bookings
                .Where(b => b.CheckInDate.Date == today)
                .SumAsync(b => b.TotalPrice);

            var monthlyRevenue = await _context.Bookings
                .Where(b => b.CheckInDate >= startOfMonth && b.CheckInDate < startOfMonth.AddMonths(1))
                .SumAsync(b => b.TotalPrice);

            var recentBookings = await _context.Bookings
                .Include(b => b.Guest)
                .Include(b => b.Room)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .Select(b => new RecentBooking
                {
                    Id = b.Id,
                    GuestName = $"{b.Guest.FirstName} {b.Guest.LastName}",
                    RoomNumber = b.Room.Number,
                    CheckInDate = b.CheckInDate,
                    CheckOutDate = b.CheckOutDate,
                    Status = b.Status
                })
                .ToListAsync();

            var upcomingTasks = await _context.Tasks
                .Include(t => t.AssignedToUser)
                .Where(t => t.Status == HotelTaskStatus.Pending && t.DueDate.HasValue && t.DueDate.Value >= DateTime.UtcNow)
                .OrderBy(t => t.DueDate)
                .Take(5)
                .Select(t => new UpcomingTask
                {
                    Id = t.Id,
                    Title = t.Title,
                    AssignedToName = $"{t.AssignedToUser.FirstName} {t.AssignedToUser.LastName}",
                    DueDate = t.DueDate,
                    Priority = t.Priority
                })
                .ToListAsync();

            return new DashboardDto
            {
                TotalRooms = totalRooms,
                AvailableRooms = availableRooms,
                OccupiedRooms = occupiedRooms,
                MaintenanceRooms = maintenanceRooms,
                TodayCheckIns = todayCheckIns,
                TodayCheckOuts = todayCheckOuts,
                PendingBookings = pendingBookings,
                PendingTasks = pendingTasks,
                PendingMaintenanceRequests = pendingMaintenanceRequests,
                TodayRevenue = todayRevenue,
                MonthlyRevenue = monthlyRevenue,
                RecentBookings = recentBookings,
                UpcomingTasks = upcomingTasks
            };
        }

        public async Task<IEnumerable<MonthlyRevenue>> GetMonthlyRevenueAsync(int year)
        {
            var monthlyData = await _context.Bookings
                .Where(b => b.CheckInDate.Year == year)
                .GroupBy(b => b.CheckInDate.Month)
                .Select(g => new MonthlyRevenue
                {
                    Year = year,
                    Month = g.Key,
                    Revenue = g.Sum(b => b.TotalPrice),
                    Bookings = g.Count()
                })
                .OrderBy(m => m.Month)
                .ToListAsync();

            return monthlyData;
        }

        public async Task<IEnumerable<RoomTypeAnalytics>> GetRoomTypeAnalyticsAsync(DateTime startDate, DateTime endDate)
        {
            var roomTypeData = await _context.Bookings
                .Include(b => b.Room)
                .Where(b => b.CheckInDate >= startDate && b.CheckInDate <= endDate)
                .GroupBy(b => b.Room.Type)
                .Select(g => new RoomTypeAnalytics
                {
                    RoomType = g.Key,
                    TotalBookings = g.Count(),
                    TotalRevenue = g.Sum(b => b.TotalPrice),
                    AverageStayDuration = g.Average(b => (b.CheckOutDate - b.CheckInDate).TotalDays)
                })
                .ToListAsync();

            // Расчет загруженности по типам номеров
            foreach (var roomType in roomTypeData)
            {
                var totalRoomsOfType = await _context.Rooms.CountAsync(r => r.Type == roomType.RoomType);
                var totalRoomNights = totalRoomsOfType * (endDate - startDate).Days;
                var occupiedRoomNights = await _context.Bookings
                    .Include(b => b.Room)
                    .Where(b => b.Room.Type == roomType.RoomType &&
                               b.CheckInDate >= startDate && b.CheckInDate <= endDate)
                    .SumAsync(b => (b.CheckOutDate - b.CheckInDate).Days);

                roomType.OccupancyRate = totalRoomNights > 0 ? (double)occupiedRoomNights / totalRoomNights * 100 : 0;
            }

            return roomTypeData;
        }

        public async Task<IEnumerable<ServiceAnalytics>> GetServiceAnalyticsAsync(DateTime startDate, DateTime endDate)
        {
            var serviceData = await _context.BookingServices
                .Include(bs => bs.Service)
                .Include(bs => bs.Booking)
                .Where(bs => bs.Booking.CheckInDate >= startDate && bs.Booking.CheckInDate <= endDate)
                .GroupBy(bs => bs.Service)
                .Select(g => new ServiceAnalytics
                {
                    ServiceId = g.Key.Id,
                    ServiceName = g.Key.Name,
                    ServiceType = g.Key.Type,
                    TotalBookings = g.Count(),
                    TotalRevenue = g.Sum(bs => bs.TotalPrice)
                })
                .ToListAsync();

            return serviceData;
        }

        private async Task<int> CalculateTotalRoomNightsAsync(DateTime startDate, DateTime endDate)
        {
            var totalRooms = await _context.Rooms.CountAsync();
            return totalRooms * (endDate - startDate).Days;
        }
    }
}
