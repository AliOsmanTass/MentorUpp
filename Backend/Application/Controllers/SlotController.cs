using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SlotController : ControllerBase
{
    private readonly ISlotService _slotService;

    public SlotController(ISlotService slotService)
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
