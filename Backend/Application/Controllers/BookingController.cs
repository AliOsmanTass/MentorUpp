using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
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

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveBooking(Guid id, [FromQuery] Guid mentorUserId)
    {
        try
        {
            await _bookingService.ApproveBookingAsync(id, mentorUserId);
            return Ok(new { message = "Rezervasyon onaylandi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/reject")]
    public async Task<IActionResult> RejectBooking(Guid id, [FromQuery] Guid mentorUserId)
    {
        try
        {
            await _bookingService.RejectBookingAsync(id, mentorUserId);
            return Ok(new { message = "Rezervasyon reddedildi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
