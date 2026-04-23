using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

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

    [HttpGet("my")]
    public async Task<IActionResult> GetMine()
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized(new { message = "Kullanici kimligi bulunamadi." });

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

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Mentor")]
    public async Task<IActionResult> ApproveBooking(Guid id)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

            await _bookingService.ApproveBookingAsync(id, userId);
            return Ok(new { message = "Rezervasyon onaylandi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Mentor")]
    public async Task<IActionResult> RejectBooking(Guid id)
    {
        try
        {
            if (!TryGetCurrentUserId(out var userId))
                return Unauthorized(new { message = "Kullanici kimligi token icinde bulunamadi." });

            await _bookingService.RejectBookingAsync(id, userId);
            return Ok(new { message = "Rezervasyon reddedildi." });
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
