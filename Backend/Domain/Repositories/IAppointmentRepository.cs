using Domain.Entities;

namespace Domain.Repositories;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(Guid id);
    Task<IEnumerable<Appointment>> GetAllAsync();
    Task<IEnumerable<Appointment>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<Appointment>> GetByMenteeIdAsync(Guid menteeId);
    Task<bool> HasOverlapAsync(Guid mentorId, Guid menteeId, DateTime startTime, DateTime endTime);

    /// <summary>
    /// Onaylı, hatırlatma gönderilmemiş randevular; slot başlangıcı verilen pencerede (ör. ~24 saat önce).
    /// </summary>
    Task<IReadOnlyList<Appointment>> GetApprovedPendingRemindersAsync(
        DateTime utcNow,
        TimeSpan reminderLeadTime,
        TimeSpan windowTolerance);

    Task AddAsync(Appointment appointment);
    Task UpdateAsync(Appointment appointment);
    Task DeleteAsync(Guid id);
}
