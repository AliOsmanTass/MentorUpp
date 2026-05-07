using Domain.Entities;

namespace Domain.Repositories;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(Guid id);
    Task<IEnumerable<Booking>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<Booking>> GetByMenteeIdAsync(Guid menteeId);
    Task<IReadOnlyList<Booking>> GetApprovedEndedAsync(DateTime utcNow);
    Task<bool> HasOverlapAsync(Guid mentorId, Guid menteeId, DateTime startTime, DateTime endTime);
    Task<bool> HasApprovedOverlapAsync(Guid mentorId, Guid menteeId, DateTime startTime, DateTime endTime);
    Task<bool> HasApprovedOverlapAsync(
        Guid mentorId,
        Guid menteeId,
        DateTime startTime,
        DateTime endTime,
        Guid excludeBookingId);
    Task AddAsync(Booking booking);
    Task UpdateAsync(Booking booking);
    Task DeleteAsync(Guid id);
}
