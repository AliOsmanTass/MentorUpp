using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IMentorRepository _mentorRepository;
    private readonly IMapper _mapper;

    public ReviewService(IReviewRepository reviewRepository, IMentorRepository mentorRepository, IMapper mapper)
    {
        _reviewRepository = reviewRepository;
        _mentorRepository = mentorRepository;
        _mapper = mapper;
    }

    public async Task<ReviewResponseDto> CreateReviewAsync(ReviewDto dto)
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

        var createdReview = await _reviewRepository.GetByIdAsync(review.Id);
        return _mapper.Map<ReviewResponseDto>(createdReview);
    }

    public async Task<IEnumerable<ReviewResponseDto>> GetByMentorIdAsync(Guid mentorId)
    {
        var reviews = await _reviewRepository.GetByMentorIdAsync(mentorId);
        return _mapper.Map<IEnumerable<ReviewResponseDto>>(reviews);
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
