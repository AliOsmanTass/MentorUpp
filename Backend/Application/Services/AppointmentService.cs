using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly IMapper _mapper;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        ISlotRepository slotRepository,
        IMapper mapper)
    {
        _appointmentRepository = appointmentRepository;
        _slotRepository = slotRepository;
        _mapper = mapper;
    }

    public async Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentDto dto)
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
        
        var createdAppointment = await _appointmentRepository.GetByIdAsync(appointment.Id);
        return _mapper.Map<AppointmentResponseDto>(createdAppointment);
    }

    public async Task<AppointmentResponseDto> ApproveAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı.");

        appointment.Status = AppointmentStatus.Approved;
        await _appointmentRepository.UpdateAsync(appointment);
        
        return _mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task<AppointmentResponseDto> CancelAppointmentAsync(Guid appointmentId)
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
        return _mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetByMentorIdAsync(Guid mentorId)
    {
        var appointments = await _appointmentRepository.GetByMentorIdAsync(mentorId);
        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments);
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetByMenteeIdAsync(Guid menteeId)
    {
        var appointments = await _appointmentRepository.GetByMenteeIdAsync(menteeId);
        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments);
    }
}
