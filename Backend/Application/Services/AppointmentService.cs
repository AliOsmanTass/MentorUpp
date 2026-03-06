using Application.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISlotRepository _slotRepository;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        ISlotRepository slotRepository)
    {
        _appointmentRepository = appointmentRepository;
        _slotRepository = slotRepository;
    }

    public async Task<Appointment> CreateAppointmentAsync(AppointmentDto dto)
    {
        var slot = await _slotRepository.GetByIdAsync(dto.SlotId);
        if (slot == null)
            throw new Exception("Slot bulunamadı.");

        if (slot.Status != SlotStatus.Available)
            throw new Exception("Bu slot uygun değil.");

        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            MentorId = dto.MentorId,
            MenteeId = dto.MenteeId,
            SlotId = dto.SlotId,
            Status = AppointmentStatus.Pending,
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow
        };

        slot.Status = SlotStatus.Booked;
        await _slotRepository.UpdateAsync(slot);

        await _appointmentRepository.AddAsync(appointment);
        return appointment;
    }

    public async Task<Appointment> ApproveAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı.");

        appointment.Status = AppointmentStatus.Approved;
        await _appointmentRepository.UpdateAsync(appointment);
        return appointment;
    }

    public async Task<Appointment> CancelAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı.");

        appointment.Status = AppointmentStatus.Cancelled;

        var slot = await _slotRepository.GetByIdAsync(appointment.SlotId);
        if (slot != null)
        {
            slot.Status = SlotStatus.Available;
            await _slotRepository.UpdateAsync(slot);
        }

        await _appointmentRepository.UpdateAsync(appointment);
        return appointment;
    }

    public async Task<IEnumerable<Appointment>> GetByMentorIdAsync(Guid mentorId)
    {
        return await _appointmentRepository.GetByMentorIdAsync(mentorId);
    }

    public async Task<IEnumerable<Appointment>> GetByMenteeIdAsync(Guid menteeId)
    {
        return await _appointmentRepository.GetByMenteeIdAsync(menteeId);
    }
}
