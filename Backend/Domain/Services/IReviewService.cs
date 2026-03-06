using Application.DTOs;
using Domain.Entities;

namespace Domain.Services;

public interface IReviewService
{
    Task<Review> CreateReviewAsync(ReviewDto dto);
    Task<IEnumerable<Review>> GetByMentorIdAsync(Guid mentorId);
}
