using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Mentor")]
public class AuthAvailabilityController : ControllerBase
{
    private readonly IMentorAvailabilityService _availabilityService;

    public AuthAvailabilityController(IMentorAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAvailabilities()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

        var list = await _availabilityService.GetMyAvailabilitiesAsync(userId);
        return Ok(list);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAvailabilities([FromBody] List<MentorAvailabilityDto> dtos)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

            var created = await _availabilityService.CreateAvailabilitiesAsync(userId, dtos);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAvailability(Guid id)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

            await _availabilityService.DeleteAvailabilityAsync(userId, id);
            return Ok(new { message = "Uygunluk silindi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("generate-slots")]
    public async Task<IActionResult> GenerateSlots([FromBody] SlotGenerationRequestDto dto)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

            var count = await _availabilityService.GenerateSlotsAsync(userId, dto);
            return Ok(new { message = "Slotlar olusturuldu.", createdCount = count });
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
