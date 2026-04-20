using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthReviewController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public AuthReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateReview([FromBody] ReviewDto dto)
    {
        try
        {
            var review = await _reviewService.CreateReviewAsync(dto);
            return Ok(new { message = "Değerlendirme eklendi.", reviewId = review.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("mentor/{mentorId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByMentor(Guid mentorId)
    {
        var reviews = await _reviewService.GetByMentorIdAsync(mentorId);
        return Ok(reviews);
    }
}
