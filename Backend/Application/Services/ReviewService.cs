using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IMentorRepository _mentorRepository;

    public ReviewService(IReviewRepository reviewRepository, IMentorRepository mentorRepository)
    {
        _reviewRepository = reviewRepository;
        _mentorRepository = mentorRepository;
    }

    public async Task<Review> CreateReviewAsync(ReviewDto dto)
    {
        var review = new Review
        {
            Id = Guid.NewGuid(),
            MentorId = dto.MentorId,
            MenteeId = dto.MenteeId,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        await _reviewRepository.AddAsync(review);

        await UpdateMentorRatingAsync(dto.MentorId);

        return review;
    }

    public async Task<IEnumerable<Review>> GetByMentorIdAsync(Guid mentorId)
    {
        return await _reviewRepository.GetByMentorIdAsync(mentorId);
    }

    private async Task UpdateMentorRatingAsync(Guid mentorId)
    {
        var reviews = await _reviewRepository.GetByMentorIdAsync(mentorId);
        var reviewList = reviews.ToList();

        if (reviewList.Count == 0) return;

        var averageRating = reviewList.Average(r => r.Rating);

        var mentor = await _mentorRepository.GetByIdAsync(mentorId);
        if (mentor != null)
        {
            mentor.Rating = Math.Round(averageRating, 2);
            await _mentorRepository.UpdateAsync(mentor);
        }
    }
}
