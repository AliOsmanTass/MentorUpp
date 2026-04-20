using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AuthBookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public AuthBookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateBooking([FromBody] BookingDto dto)
    {
        try
        {
            var booking = await _bookingService.CreateBookingAsync(dto);
            return Ok(new { message = "Rezervasyon talebi olusturuldu.", bookingId = booking.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBooking(Guid id)
    {
        var booking = await _bookingService.GetBookingByIdAsync(id);
        if (booking == null)
            return NotFound(new { message = "Rezervasyon bulunamadi." });

        return Ok(booking);
    }

    [HttpGet("user")]
    public async Task<IActionResult> GetByUser([FromQuery] Guid userId)
    {
        try
        {
            var bookings = await _bookingService.GetBookingsByUserAsync(userId);
            return Ok(bookings);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
