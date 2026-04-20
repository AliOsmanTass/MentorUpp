using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AvailabilityController : ControllerBase
{
    private readonly IMentorAvailabilityService _availabilityService;

    public AvailabilityController(IMentorAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMyAvailabilities([FromQuery] Guid mentorUserId)
    {
        try
        {
            var list = await _availabilityService.GetMyAvailabilitiesAsync(mentorUserId);
            return Ok(list);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreateAvailabilities(
        [FromQuery] Guid mentorUserId,
        [FromBody] List<MentorAvailabilityDto> dtos)
    {
        try
        {
            var created = await _availabilityService.CreateAvailabilitiesAsync(mentorUserId, dtos);
            return Ok(created);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAvailability(Guid id, [FromQuery] Guid mentorUserId)
    {
        try
        {
            await _availabilityService.DeleteAvailabilityAsync(mentorUserId, id);
            return Ok(new { message = "Uygunluk silindi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("generate-slots")]
    public async Task<IActionResult> GenerateSlots(
        [FromQuery] Guid mentorUserId,
        [FromBody] SlotGenerationRequestDto dto)
    {
        try
        {
            var count = await _availabilityService.GenerateSlotsAsync(mentorUserId, dto);
            return Ok(new { message = "Slotlar olusturuldu.", createdCount = count });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
