using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuthAdminController : ControllerBase
{
    private readonly IMentorService _mentorService;
    private readonly IUserService _userService;

    public AuthAdminController(IMentorService mentorService, IUserService userService)
    {
        _mentorService = mentorService;
        _userService = userService;
    }

    [HttpPut("mentors/{id}/approve")]
    public async Task<IActionResult> ApproveMentor(Guid id)
    {
        try
        {
            await _mentorService.ApproveMentorAsync(id);
            return Ok(new
            {
                message = "Mentor onaylandı. Yeni yetkilerin aktif olması için kullanıcı tekrar giriş yapmalıdır.",
                applicationStatus = "Approved",
                requiresRelogin = true
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("mentors/{id}/reject")]
    public async Task<IActionResult> RejectMentor(Guid id)
    {
        try
        {
            await _mentorService.RejectMentorAsync(id);
            return Ok(new { message = "Mentor başvurusu reddedildi." });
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
        var users = await _userService.GetAllUsersAsync();
        return Ok(users);
    }
}
