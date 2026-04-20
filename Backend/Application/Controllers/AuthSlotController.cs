using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthSlotController : ControllerBase
{
    private readonly ISlotService _slotService;

    public AuthSlotController(ISlotService slotService)
    {
        _slotService = slotService;
    }

    [HttpGet("mentor/{mentorId}")]
    public async Task<IActionResult> GetAvailableSlots(
        Guid mentorId,
        [FromQuery] DateTime startFrom,
        [FromQuery] DateTime endTo)
    {
        try
        {
            var slots = await _slotService.GetAvailableSlotsAsync(mentorId, startFrom, endTo);
            return Ok(slots);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
