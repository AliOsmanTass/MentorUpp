using Domain.Entities;

namespace Domain.Repositories;

public interface IMentorRepository
{
    Task<Mentor?> GetByIdAsync(Guid id);
    Task<Mentor?> GetByUserIdAsync(Guid userId);
    Task<IEnumerable<Mentor>> GetAllAsync();
    Task<IEnumerable<Mentor>> GetApprovedMentorsAsync();
    Task AddAsync(Mentor mentor);
    Task UpdateAsync(Mentor mentor);
    Task DeleteAsync(Guid id);
}
