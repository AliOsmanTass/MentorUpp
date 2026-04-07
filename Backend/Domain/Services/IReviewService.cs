using Domain.DTOs;

namespace Domain.Services;

public interface IReviewService
{
    Task<ReviewResponseDto> CreateReviewAsync(ReviewDto dto);
    Task<IEnumerable<ReviewResponseDto>> GetByMentorIdAsync(Guid mentorId);
}
