using Domain.Entities;

namespace Domain.Repositories;

public interface ISlotRepository
{
    Task<MentorSlot?> GetByIdAsync(Guid id);
    Task<IEnumerable<MentorSlot>> GetAllAsync();
    Task<IEnumerable<MentorSlot>> GetByMentorIdAsync(Guid mentorId);
    Task AddAsync(MentorSlot slot);
    Task UpdateAsync(MentorSlot slot);
    Task DeleteAsync(Guid id);
}
