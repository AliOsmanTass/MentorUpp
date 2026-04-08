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
    private readonly IUserRepository _userRepository;
    private readonly IMentorRepository _mentorRepository;
    private readonly INotificationService _notificationService;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        ISlotRepository slotRepository,
        IUserRepository userRepository,
        IMentorRepository mentorRepository,
        INotificationService notificationService)
    {
        _appointmentRepository = appointmentRepository;
        _slotRepository = slotRepository;
        _userRepository = userRepository;
        _mentorRepository = mentorRepository;
        _notificationService = notificationService;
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

        // Mentora yeni randevu bildirimi gönder
        try
        {
            var mentor = await _mentorRepository.GetByIdAsync(dto.MentorId);
            var mentee = await _userRepository.GetByIdAsync(dto.MenteeId);
            if (mentor?.User != null && mentee != null)
            {
                await _notificationService.SendAppointmentCreatedEmailAsync(
                    mentor.User.Email, mentee.Name, slot.StartTime);
            }
        }
        catch (Exception)
        {
            // Email gönderim hatası randevu oluşturmayı bloklamaz
        }

        return appointment;
    }

    public async Task<Appointment> ApproveAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(appointmentId);
        if (appointment == null)
            throw new Exception("Randevu bulunamadı.");

        appointment.Status = AppointmentStatus.Approved;
        await _appointmentRepository.UpdateAsync(appointment);

        // Mentee'ye onay bildirimi gönder
        try
        {
            var mentee = await _userRepository.GetByIdAsync(appointment.MenteeId);
            var mentor = await _mentorRepository.GetByIdAsync(appointment.MentorId);
            var slot = await _slotRepository.GetByIdAsync(appointment.SlotId);
            if (mentee != null && mentor?.User != null && slot != null)
            {
                await _notificationService.NotifyAppointmentApprovedAsync(
                    mentor.User.Email,
                    mentee.Email,
                    mentor.User.Name,
                    mentee.Name,
                    slot.StartTime);
            }
        }
        catch (Exception)
        {
            // Email gönderim hatası onay işlemini bloklamaz
        }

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

        // İptal bildirimi gönder (hem mentor hem mentee'ye)
        try
        {
            var mentee = await _userRepository.GetByIdAsync(appointment.MenteeId);
            var mentor = await _mentorRepository.GetByIdAsync(appointment.MentorId);
            var startTime = slot?.StartTime ?? DateTime.MinValue;

            if (mentee != null && mentor?.User != null)
            {
                await _notificationService.SendAppointmentCancelledEmailAsync(
                    mentee.Email, $"{mentor.User.Name} (Mentor)", startTime);
                await _notificationService.SendAppointmentCancelledEmailAsync(
                    mentor.User.Email, $"{mentee.Name} (Mentee)", startTime);
            }
        }
        catch (Exception)
        {
            // Email gönderim hatası iptal işlemini bloklamaz
        }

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

