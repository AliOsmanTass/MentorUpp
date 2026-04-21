using Domain.Entities;

namespace Domain.Repositories;

public interface ISlotRepository
{
    Task<MentorSlot?> GetByIdAsync(Guid id);
    Task<IEnumerable<MentorSlot>> GetAllAsync();
    Task<IEnumerable<MentorSlot>> GetByMentorIdAsync(Guid mentorId);
    Task<IEnumerable<MentorSlot>> GetAvailableByMentorAndRangeAsync(
        Guid mentorId,
        DateTime startFrom,
        DateTime endTo);
    Task<MentorSlot?> GetByMentorAndTimeAsync(Guid mentorId, DateTime startTime, DateTime endTime);
    Task<MentorSlot?> GetAvailableSlotForMentorAsync(Guid mentorId, DateTime startTime, DateTime endTime);
    Task<bool> HasSlotAsync(Guid mentorId, DateTime startTime, DateTime endTime);
    Task AddAsync(MentorSlot slot);
    Task AddRangeAsync(IEnumerable<MentorSlot> slots);
    Task UpdateAsync(MentorSlot slot);
    Task DeleteAsync(Guid id);
}
