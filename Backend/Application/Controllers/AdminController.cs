using Application.Services;
using Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly MentorService _mentorService;
    private readonly IUserRepository _userRepository;

    public AdminController(MentorService mentorService, IUserRepository userRepository)
    {
        _mentorService = mentorService;
        _userRepository = userRepository;
    }

    [HttpPut("mentors/{id}/approve")]
    public async Task<IActionResult> ApproveMentor(Guid id)
    {
        try
        {
            await _mentorService.ApproveMentorAsync(id);
            return Ok(new { message = "Mentor onaylandı." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("mentors")]
    public async Task<IActionResult> GetAllMentors()
    {
        var mentors = await _mentorService.GetAllMentorsAsync();
        return Ok(mentors);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userRepository.GetAllAsync();
        return Ok(users);
    }
}
