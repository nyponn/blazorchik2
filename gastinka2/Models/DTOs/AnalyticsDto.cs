namespace gastinka2.Models.DTOs
{
    public class AnalyticsDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalBookings { get; set; }
        public int TotalGuests { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageBookingValue { get; set; }
        public double AverageStayDuration { get; set; }
        public double OccupancyRate { get; set; }
        public List<RoomTypeAnalytics> RoomTypeAnalytics { get; set; } = new List<RoomTypeAnalytics>();
        public List<ServiceAnalytics> ServiceAnalytics { get; set; } = new List<ServiceAnalytics>();
        public List<MonthlyRevenue> MonthlyRevenue { get; set; } = new List<MonthlyRevenue>();
    }

    public class RoomTypeAnalytics
    {
        public RoomType RoomType { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public double OccupancyRate { get; set; }
        public double AverageStayDuration { get; set; }
    }

    public class ServiceAnalytics
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public ServiceType ServiceType { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
    }

    public class MonthlyRevenue
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
        public int Bookings { get; set; }
    }

    public class DashboardDto
    {
        public int TotalRooms { get; set; }
        public int AvailableRooms { get; set; }
        public int OccupiedRooms { get; set; }
        public int MaintenanceRooms { get; set; }
        public int TodayCheckIns { get; set; }
        public int TodayCheckOuts { get; set; }
        public int PendingBookings { get; set; }
        public int PendingTasks { get; set; }
        public int PendingMaintenanceRequests { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public List<RecentBooking> RecentBookings { get; set; } = new List<RecentBooking>();
        public List<UpcomingTask> UpcomingTasks { get; set; } = new List<UpcomingTask>();
    }

    public class RecentBooking
    {
        public int Id { get; set; }
        public string GuestName { get; set; } = string.Empty;
        public string RoomNumber { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public BookingStatus Status { get; set; }
    }

    public class UpcomingTask
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AssignedToName { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public TaskPriority Priority { get; set; }
    }

    public class ReportRequestDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? ReportType { get; set; }
        public List<string>? Filters { get; set; }
    }
}
