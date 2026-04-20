using Domain.Entities;

namespace Domain.Repositories;

public interface IMentorAvailabilityRepository
{
    Task<MentorAvailability?> GetByIdAsync(Guid id);
    Task<IEnumerable<MentorAvailability>> GetByMentorIdAsync(Guid mentorId);
    Task<bool> HasOverlapAsync(Guid mentorId, DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime);
    Task AddAsync(MentorAvailability availability);
    Task AddRangeAsync(IEnumerable<MentorAvailability> availabilities);
    Task DeleteAsync(Guid id);
}
