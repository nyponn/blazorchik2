using AutoMapper;
using gastinka2.Models;
using gastinka2.Models.DTOs;

namespace gastinka2.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<User, UserResponseDto>();
            CreateMap<CreateUserDto, User>();
            CreateMap<UpdateUserDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Room mappings
            CreateMap<Room, RoomResponseDto>();
            CreateMap<CreateRoomDto, Room>();
            CreateMap<UpdateRoomDto, Room>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Booking mappings
            CreateMap<Booking, BookingResponseDto>()
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => $"{src.Guest.FirstName} {src.Guest.LastName}"))
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room.Number))
                .ForMember(dest => dest.RoomType, opt => opt.MapFrom(src => src.Room.Type))
                .ForMember(dest => dest.Services, opt => opt.MapFrom(src => src.BookingServices.Select(bs => bs.Service)));
            
            CreateMap<CreateBookingDto, Booking>();
            CreateMap<UpdateBookingDto, Booking>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Service mappings
            CreateMap<Service, ServiceResponseDto>();
            CreateMap<CreateServiceDto, Service>();
            CreateMap<UpdateServiceDto, Service>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Task mappings
            CreateMap<HotelTask, TaskResponseDto>()
                .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => $"{src.AssignedToUser.FirstName} {src.AssignedToUser.LastName}"))
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room != null ? src.Room.Number : null))
                .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service != null ? src.Service.Name : null));
            
            CreateMap<CreateTaskDto, HotelTask>();
            CreateMap<UpdateTaskDto, HotelTask>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Review mappings
            CreateMap<Review, ReviewResponseDto>()
                .ForMember(dest => dest.GuestName, opt => opt.MapFrom(src => $"{src.Guest.FirstName} {src.Guest.LastName}"));
            
            CreateMap<CreateReviewDto, Review>();
            CreateMap<UpdateReviewDto, Review>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // ChatMessage mappings
            CreateMap<ChatMessage, ChatMessageResponseDto>()
                .ForMember(dest => dest.SenderName, opt => opt.MapFrom(src => $"{src.Sender.FirstName} {src.Sender.LastName}"))
                .ForMember(dest => dest.ReceiverName, opt => opt.MapFrom(src => src.Receiver != null ? $"{src.Receiver.FirstName} {src.Receiver.LastName}" : null));
            
            CreateMap<CreateChatMessageDto, ChatMessage>();

            // MaintenanceRequest mappings
            CreateMap<MaintenanceRequest, MaintenanceRequestResponseDto>()
                .ForMember(dest => dest.RequestedByUserName, opt => opt.MapFrom(src => $"{src.RequestedByUser.FirstName} {src.RequestedByUser.LastName}"))
                .ForMember(dest => dest.AssignedToUserName, opt => opt.MapFrom(src => src.AssignedToUser != null ? $"{src.AssignedToUser.FirstName} {src.AssignedToUser.LastName}" : null))
                .ForMember(dest => dest.RoomNumber, opt => opt.MapFrom(src => src.Room != null ? src.Room.Number : null));
            
            CreateMap<CreateMaintenanceRequestDto, MaintenanceRequest>();
            CreateMap<UpdateMaintenanceRequestDto, MaintenanceRequest>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
