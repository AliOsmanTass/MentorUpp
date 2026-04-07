using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> CreateMentorProfile([FromQuery] Guid userId, [FromBody] MentorDto dto)
    {
        try
        {
            var mentor = await _mentorService.CreateMentorProfileAsync(userId, dto);
            return Ok(new { message = "Mentor profili oluşturuldu.", mentorId = mentor.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
