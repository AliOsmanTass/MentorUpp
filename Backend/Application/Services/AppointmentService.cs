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
    private readonly INotificationService _notificationService;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        ISlotRepository slotRepository,
        IMapper mapper,
        INotificationService notificationService)
    {
        _appointmentRepository = appointmentRepository;
        _slotRepository = slotRepository;
        _mapper = mapper;
        _notificationService = notificationService;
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

        try
        {
            await _notificationService.SendAppointmentCreatedEmailAsync(
                createdAppointment!.Mentor.User.Email,
                createdAppointment.Mentee.Name,
                createdAppointment.Slot.StartTime);
        }
        catch (Exception) { }

        return _mapper.Map<AppointmentResponseDto>(createdAppointment);
    }

    public async Task<AppointmentResponseDto> ApproveAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı.");

        appointment.Status = AppointmentStatus.Approved;
        await _appointmentRepository.UpdateAsync(appointment);

        try
        {
            await _notificationService.NotifyAppointmentApprovedAsync(
                appointment.Mentor.User.Email,
                appointment.Mentee.Email,
                appointment.Mentor.User.Name,
                appointment.Mentee.Name,
                appointment.Slot.StartTime);
        }
        catch (Exception) { }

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

        try
        {
            await _notificationService.SendAppointmentCancelledEmailAsync(
                appointment.Mentee.Email,
                appointment.Mentor.User.Name,
                appointment.Slot.StartTime);

            await _notificationService.SendAppointmentCancelledEmailAsync(
                appointment.Mentor.User.Email,
                appointment.Mentee.Name,
                appointment.Slot.StartTime);
        }
        catch (Exception) { }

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

    public async Task<IEnumerable<AppointmentResponseDto>> GetMyBookingsAsync(Guid userId, string? filter)
    {
        var appointments = await _appointmentRepository.GetByMenteeIdAsync(userId);

        var filtered = filter?.ToLowerInvariant() switch
        {
            "upcoming" => appointments.Where(a => a.Slot.StartTime > DateTime.UtcNow),
            "past"     => appointments.Where(a => a.Slot.StartTime <= DateTime.UtcNow),
            _          => appointments
        };

        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(filtered);
    }
}
