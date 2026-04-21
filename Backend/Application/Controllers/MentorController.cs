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
    [AllowAnonymous]
    public async Task<IActionResult> GetMentors()
    {
        var mentors = await _mentorService.GetApprovedMentorsAsync();
        return Ok(mentors);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetMentor(Guid id)
    {
        var mentor = await _mentorService.GetMentorByIdAsync(id);
        if (mentor == null)
            return NotFound(new { message = "Mentor bulunamadı." });

        return Ok(mentor);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateMentorProfile([FromBody] MentorDto dto)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanıcı kimliği token içinde bulunamadı." });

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

    [HttpGet("application-status")]
    [Authorize]
    public async Task<IActionResult> GetApplicationStatus()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized(new { message = "Kullanıcı kimliği token içinde bulunamadı." });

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
