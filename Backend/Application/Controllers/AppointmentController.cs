using Domain.DTOs;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AppointmentController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IBookingService _bookingService;

    public AppointmentController(IAppointmentService appointmentService, IBookingService bookingService)
    {
        _appointmentService = appointmentService;
        _bookingService = bookingService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] AppointmentDto dto)
    {
        try
        {
            var appointment = await _appointmentService.CreateAppointmentAsync(dto);
            return Ok(new { message = "Randevu oluşturuldu.", appointmentId = appointment.Id });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveAppointment(Guid id)
    {
        try
        {
            var appointment = await _appointmentService.ApproveAppointmentAsync(id);
            return Ok(new { message = "Randevu onaylandı." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelAppointment(Guid id)
    {
        try
        {
            var appointment = await _appointmentService.CancelAppointmentAsync(id);
            return Ok(new { message = "Randevu iptal edildi." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("mentor/{mentorId}")]
    public async Task<IActionResult> GetByMentor(Guid mentorId)
    {
        var appointments = await _appointmentService.GetByMentorIdAsync(mentorId);
        return Ok(appointments);
    }

    [HttpGet("mentee/{menteeId}")]
    public async Task<IActionResult> GetByMentee(Guid menteeId)
    {
        var appointments = await _appointmentService.GetByMenteeIdAsync(menteeId);
        return Ok(appointments);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings([FromQuery] string? filter)
    {
        if (!TryGetCurrentUserId(out var userId))
            return Unauthorized(new { message = "Kullanıcı kimliği token içinde bulunamadı." });

        var bookings = await _bookingService.GetBookingsByUserAsync(userId);

        var filtered = filter?.ToLowerInvariant() switch
        {
            "upcoming" => bookings.Where(b => b.StartTime > DateTime.UtcNow),
            "past"     => bookings.Where(b => b.StartTime <= DateTime.UtcNow),
            _          => bookings
        };

        return Ok(filtered);
    }

    private bool TryGetCurrentUserId(out Guid userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return Guid.TryParse(value, out userId);
    }
}
