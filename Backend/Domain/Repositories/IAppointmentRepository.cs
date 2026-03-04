using Domain.Entities;

namespace Domain.Repositories;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(Guid id);
    Task<IEnumerable<Appointment>> GetAllAsync();
    Task<IEnumerable<Appointment>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<Appointment>> GetByMenteeIdAsync(Guid menteeId);
    Task AddAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task DeleteAsync(Guid id);
}
