using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Application.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentController : ControllerBase
{
    private readonly AppointmentService _appointmentService;

    public AppointmentController(AppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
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
}
