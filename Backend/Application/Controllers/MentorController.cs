using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MentorController : ControllerBase
{
    private readonly IMentorService _mentorService;

    public MentorController(IMentorService mentorService)
    {
        _mentorService = mentorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMentors()
    {
        var mentors = await _mentorService.GetApprovedMentorsAsync();
        return Ok(mentors);
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchMentors([FromQuery] MentorSearchDto search)
    {
        var result = await _mentorService.SearchAsync(search);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetMentor(Guid id)
    {
        var mentor = await _mentorService.GetMentorByIdAsync(id);
        if (mentor == null)
            return NotFound(new { message = "Mentor bulunamadı." });

        return Ok(mentor);
    }

    [HttpPost]
    public async Task<IActionResult> CreateMentorProfile([FromQuery] Guid userId, [FromBody] MentorDto dto)
    {
        try
        {
            var mentor = await _mentorService.CreateMentorProfileAsync(userId, dto);
            return Ok(new
            {
                message = "Mentor başvurunuz alındı. Admin onayı bekleniyor.",
                mentorId = mentor.Id,
                applicationStatus = "Pending",
                requiresRelogin = false
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("application-status/{userId}")]
    public async Task<IActionResult> GetApplicationStatus(Guid userId)
    {
        var status = await _mentorService.GetMyApplicationStatusAsync(userId);
        return Ok(status);
    }

    [HttpPut("{id}/categories")]
    [Authorize]
    public async Task<IActionResult> AssignCategories(Guid id, [FromBody] List<MentorCategoryDto> categories)
    {
        try
        {
            await _mentorService.AssignCategoriesAsync(id, categories);
            return Ok(new { message = "Kategoriler güncellendi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);

        return Guid.TryParse(userIdValue, out userId);
    }
}
