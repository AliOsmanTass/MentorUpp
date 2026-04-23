using Domain.DTOs;

namespace Domain.Services;

public interface IMentorService
{
    Task<IEnumerable<MentorResponseDto>> GetApprovedMentorsAsync();
    Task<IEnumerable<MentorResponseDto>> GetAllMentorsAsync();
    Task<MentorResponseDto?> GetMentorByIdAsync(Guid id);
    Task<PagedResult<MentorResponseDto>> SearchAsync(MentorSearchDto search);
    Task<MentorResponseDto> CreateMentorProfileAsync(Guid userId, MentorDto dto);
    Task<MentorApplicationStatusDto> GetMyApplicationStatusAsync(Guid userId);
    Task ApproveMentorAsync(Guid mentorId);
    Task RejectMentorAsync(Guid mentorId);
    Task AssignCategoriesAsync(Guid mentorId, List<MentorCategoryDto> categories);
}
