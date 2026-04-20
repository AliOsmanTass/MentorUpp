using Domain.DTOs;

namespace Domain.Services;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(BookingDto dto);
    Task<BookingResponseDto?> GetBookingByIdAsync(Guid id);
    Task<IEnumerable<BookingResponseDto>> GetBookingsByUserAsync(Guid userId);
}
