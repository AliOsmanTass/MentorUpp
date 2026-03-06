using Application.DTOs;
using Domain.Entities;

namespace Domain.Services;

public interface IMentorService
{
    Task<IEnumerable<Mentor>> GetApprovedMentorsAsync();
    Task<IEnumerable<Mentor>> GetAllMentorsAsync();
    Task<Mentor?> GetMentorByIdAsync(Guid id);
    Task<Mentor> CreateMentorProfileAsync(Guid userId, MentorDto dto);
    Task ApproveMentorAsync(Guid mentorId);
}
