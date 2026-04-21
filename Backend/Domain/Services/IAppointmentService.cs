using Domain.DTOs;

namespace Domain.Services;

public interface IAppointmentService
{
    Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentDto dto);
    Task<AppointmentResponseDto> ApproveAppointmentAsync(Guid appointmentId);
    Task<AppointmentResponseDto> CancelAppointmentAsync(Guid appointmentId);
    Task<IEnumerable<AppointmentResponseDto>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<AppointmentResponseDto>> GetByMenteeIdAsync(Guid menteeId);
    Task<IEnumerable<AppointmentResponseDto>> GetMyBookingsAsync(Guid userId, string? filter);
}
