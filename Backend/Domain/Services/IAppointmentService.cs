using Application.DTOs;
using Domain.Entities;

namespace Domain.Services;

public interface IAppointmentService
{
    Task<Appointment> CreateAppointmentAsync(AppointmentDto dto);
    Task<Appointment> ApproveAppointmentAsync(Guid appointmentId);
    Task<Appointment> CancelAppointmentAsync(Guid appointmentId);
    Task<IEnumerable<Appointment>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<Appointment>> GetByMenteeIdAsync(Guid menteeId);
}
