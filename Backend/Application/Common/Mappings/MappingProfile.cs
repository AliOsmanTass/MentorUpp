using AutoMapper;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User Mappings
        CreateMap<User, UserResponseDto>();

        // Category Mappings
        CreateMap<Category, CategoryResponseDto>();
        CreateMap<MentorCategory, MentorCategoryResponseDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

        // Mentor Mappings
        CreateMap<Mentor, MentorResponseDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.Name))
            .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(dest => dest.IsApproved, opt => opt.MapFrom(src => src.Approved))
            .ForMember(dest => dest.ExperienceLevel, opt => opt.MapFrom(src => src.ExperienceLevel))
            .ForMember(dest => dest.Categories, opt => opt.MapFrom(src => src.MentorCategories))
            .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src =>
                src.Reviews != null && src.Reviews.Count > 0
                    ? (decimal?)src.Reviews.Average(r => (decimal)r.Rating)
                    : null))
            .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src =>
                src.Reviews != null ? src.Reviews.Count : 0));

        // Appointment Mappings
        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(dest => dest.MentorId, opt => opt.MapFrom(src => src.Slot.MentorId))
            .ForMember(dest => dest.MentorName, opt => opt.MapFrom(src => src.Slot.Mentor.User.Name))
            .ForMember(dest => dest.MenteeName, opt => opt.MapFrom(src => src.Mentee.Name))
            .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.Slot.StartTime))
            .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.Slot.EndTime))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Slot.Mentor.Price));

        // Booking Mappings
        CreateMap<Booking, BookingResponseDto>()
            .ForMember(dest => dest.MentorName, opt => opt.MapFrom(src => src.Mentor.User.Name))
            .ForMember(dest => dest.MenteeName, opt => opt.MapFrom(src => src.Mentee.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Mentor.Price));

        // Mentor Availability Mappings
        CreateMap<MentorAvailability, MentorAvailabilityResponseDto>();

        // Slot Mappings
        CreateMap<MentorSlot, MentorSlotResponseDto>();

        // Review Mappings
        CreateMap<Review, ReviewResponseDto>()
            .ForMember(dest => dest.MenteeName, opt => opt.MapFrom(src => src.Mentee.Name));
    }
}
