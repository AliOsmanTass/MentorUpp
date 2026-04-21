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
    private readonly IBookingRepository _bookingRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IBookingRepository bookingRepository,
        ISlotRepository slotRepository,
        IMapper mapper,
        INotificationService notificationService)
    {
        _appointmentRepository = appointmentRepository;
        _bookingRepository = bookingRepository;
        _slotRepository = slotRepository;
        _mapper = mapper;
        _notificationService = notificationService;
    }

    public async Task<AppointmentResponseDto> CreateAppointmentAsync(AppointmentDto dto)
    {
        ValidateAppointmentRequest(dto);

        var slot = await _slotRepository.GetByIdAsync(dto.SlotId);
        if (slot == null)
            throw new Exception("Slot bulunamadı.");

        if (slot.MentorId != dto.MentorId)
            throw new Exception("Slot mentor ile eslesmiyor.");

        if (slot.Status != SlotStatus.Available)
            throw new Exception("Bu slot uygun değil.");

        var hasAppointmentOverlap = await _appointmentRepository.HasOverlapAsync(
            dto.MentorId,
            dto.MenteeId,
            slot.StartTime,
            slot.EndTime);
        if (hasAppointmentOverlap)
            throw new Exception("Bu zaman araliginda baska bir randevu var.");

        var hasApprovedBookingOverlap = await _bookingRepository.HasApprovedOverlapAsync(
            dto.MentorId,
            dto.MenteeId,
            slot.StartTime,
            slot.EndTime);
        if (hasApprovedBookingOverlap)
            throw new Exception("Bu zaman araliginda onayli rezervasyon var.");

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

    private static void ValidateAppointmentRequest(AppointmentDto dto)
    {
        if (dto.MentorId == Guid.Empty)
            throw new Exception("Mentor kimligi zorunludur.");

        if (dto.MenteeId == Guid.Empty)
            throw new Exception("Mentee kimligi zorunludur.");

        if (dto.SlotId == Guid.Empty)
            throw new Exception("Slot kimligi zorunludur.");

        if (dto.Note != null && dto.Note.Length > 500)
            throw new Exception("Not en fazla 500 karakter olabilir.");
    }
}
