using Domain.DTOs;

namespace Domain.Services;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(BookingDto dto);
    Task<BookingResponseDto?> GetBookingByIdAsync(Guid id);
    Task<IEnumerable<BookingResponseDto>> GetBookingsByUserAsync(Guid userId);
    Task<BookingResponseDto> ApproveBookingAsync(Guid bookingId, Guid mentorUserId);
    Task<BookingResponseDto> RejectBookingAsync(Guid bookingId, Guid mentorUserId);
}
