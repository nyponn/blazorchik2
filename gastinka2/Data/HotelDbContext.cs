using Microsoft.EntityFrameworkCore;
using gastinka2.Models;

namespace gastinka2.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<BookingService> BookingServices { get; set; }
        public DbSet<HotelTask> Tasks { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<MaintenanceRequest> MaintenanceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Email).IsRequired();
                entity.Property(e => e.FirstName).IsRequired();
                entity.Property(e => e.LastName).IsRequired();
                entity.Property(e => e.PhoneNumber).IsRequired();
                entity.Property(e => e.Role).IsRequired();
            });

            // Room configuration
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Number).IsUnique();
                entity.Property(e => e.Number).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Capacity).IsRequired();
                entity.Property(e => e.PricePerNight).IsRequired().HasPrecision(18, 2);
            });

            // Booking configuration
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.GuestId).IsRequired();
                entity.Property(e => e.RoomId).IsRequired();
                entity.Property(e => e.CheckInDate).IsRequired();
                entity.Property(e => e.CheckOutDate).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.NumberOfGuests).IsRequired();
                entity.Property(e => e.TotalPrice).IsRequired().HasPrecision(18, 2);

                entity.HasOne(e => e.Guest)
                    .WithMany(e => e.Bookings)
                    .HasForeignKey(e => e.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Room)
                    .WithMany(e => e.Bookings)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ConfirmedByAdmin)
                    .WithMany()
                    .HasForeignKey(e => e.ConfirmedByAdminId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Service configuration
            modelBuilder.Entity<Service>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Price).IsRequired().HasPrecision(18, 2);
                entity.Property(e => e.DurationMinutes).IsRequired();
                entity.Property(e => e.MaxCapacity).IsRequired();
            });

            // BookingService configuration
            modelBuilder.Entity<BookingService>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BookingId).IsRequired();
                entity.Property(e => e.ServiceId).IsRequired();
                entity.Property(e => e.ScheduledDateTime).IsRequired();
                entity.Property(e => e.Quantity).IsRequired();
                entity.Property(e => e.TotalPrice).IsRequired().HasPrecision(18, 2);

                entity.HasOne(e => e.Booking)
                    .WithMany(e => e.BookingServices)
                    .HasForeignKey(e => e.BookingId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Service)
                    .WithMany(e => e.BookingServices)
                    .HasForeignKey(e => e.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Task configuration
            modelBuilder.Entity<HotelTask>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.Priority).IsRequired();
                entity.Property(e => e.AssignedToUserId).IsRequired();

                entity.HasOne(e => e.AssignedToUser)
                    .WithMany(e => e.AssignedTasks)
                    .HasForeignKey(e => e.AssignedToUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Room)
                    .WithMany(e => e.Tasks)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.Service)
                    .WithMany(e => e.Tasks)
                    .HasForeignKey(e => e.ServiceId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Review configuration
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.GuestId).IsRequired();
                entity.Property(e => e.BookingId).IsRequired();
                entity.Property(e => e.Rating).IsRequired();
                entity.Property(e => e.Comment).IsRequired();
                entity.Property(e => e.Status).IsRequired();

                entity.HasOne(e => e.Guest)
                    .WithMany(e => e.Reviews)
                    .HasForeignKey(e => e.GuestId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Booking)
                    .WithMany()
                    .HasForeignKey(e => e.BookingId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.ApprovedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.ApprovedByUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ChatMessage configuration
            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SenderId).IsRequired();
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.Type).IsRequired();

                entity.HasOne(e => e.Sender)
                    .WithMany(e => e.SentMessages)
                    .HasForeignKey(e => e.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Receiver)
                    .WithMany()
                    .HasForeignKey(e => e.ReceiverId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // MaintenanceRequest configuration
            modelBuilder.Entity<MaintenanceRequest>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired();
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.RequestedByUserId).IsRequired();
                entity.Property(e => e.EstimatedCost).HasPrecision(18, 2);
                entity.Property(e => e.ActualCost).HasPrecision(18, 2);

                entity.HasOne(e => e.Room)
                    .WithMany()
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.RequestedByUser)
                    .WithMany()
                    .HasForeignKey(e => e.RequestedByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AssignedToUser)
                    .WithMany()
                    .HasForeignKey(e => e.AssignedToUserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed rooms
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, Number = "101", Type = RoomType.Standard, Status = RoomStatus.Available, Capacity = 2, PricePerNight = 100, Description = "Стандартный номер с видом на сад", Amenities = "Wi-Fi, Кондиционер, Телевизор", HasBalcony = true, HasSeaView = false },
                new Room { Id = 2, Number = "102", Type = RoomType.Standard, Status = RoomStatus.Available, Capacity = 2, PricePerNight = 100, Description = "Стандартный номер с видом на сад", Amenities = "Wi-Fi, Кондиционер, Телевизор", HasBalcony = true, HasSeaView = false },
                new Room { Id = 3, Number = "201", Type = RoomType.Deluxe, Status = RoomStatus.Available, Capacity = 3, PricePerNight = 150, Description = "Улучшенный номер с видом на море", Amenities = "Wi-Fi, Кондиционер, Телевизор, Мини-бар", HasBalcony = true, HasSeaView = true },
                new Room { Id = 4, Number = "202", Type = RoomType.Deluxe, Status = RoomStatus.Available, Capacity = 3, PricePerNight = 150, Description = "Улучшенный номер с видом на море", Amenities = "Wi-Fi, Кондиционер, Телевизор, Мини-бар", HasBalcony = true, HasSeaView = true },
                new Room { Id = 5, Number = "301", Type = RoomType.Suite, Status = RoomStatus.Available, Capacity = 4, PricePerNight = 250, Description = "Люкс с отдельной гостиной", Amenities = "Wi-Fi, Кондиционер, Телевизор, Мини-бар, Джакузи", HasBalcony = true, HasSeaView = true },
                new Room { Id = 6, Number = "401", Type = RoomType.Presidential, Status = RoomStatus.Available, Capacity = 6, PricePerNight = 500, Description = "Президентский люкс", Amenities = "Wi-Fi, Кондиционер, Телевизор, Мини-бар, Джакузи, Персональный дворецкий", HasBalcony = true, HasSeaView = true }
            );

            // Seed services
            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Завтрак в ресторане", Type = ServiceType.Restaurant, Description = "Континентальный завтрак", Price = 25, DurationMinutes = 60, MaxCapacity = 50, Location = "Ресторан 'Морской бриз'" },
                new Service { Id = 2, Name = "Спа-процедуры", Type = ServiceType.Spa, Description = "Массаж и релаксация", Price = 80, DurationMinutes = 90, MaxCapacity = 10, Location = "Спа-центр" },
                new Service { Id = 3, Name = "Экскурсия по городу", Type = ServiceType.Excursion, Description = "Обзорная экскурсия по историческому центру", Price = 50, DurationMinutes = 180, MaxCapacity = 20, Location = "Встреча в лобби" },
                new Service { Id = 4, Name = "Трансфер в аэропорт", Type = ServiceType.Transportation, Description = "Комфортабельный трансфер", Price = 30, DurationMinutes = 45, MaxCapacity = 4, Location = "Подъезд отеля" }
            );

            // Seed admin user
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FirstName = "Администратор", LastName = "Системы", Email = "admin@hotel.com", PhoneNumber = "+7-999-123-45-67", Role = UserRole.Administrator, CreatedAt = DateTime.UtcNow, IsActive = true }
            );
        }
    }
}
