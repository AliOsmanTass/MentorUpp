using Domain.Services;
using Infrastructure.Email;

namespace Application.Services;

/// <summary>
/// Yüksek seviye bildirim servisi.
/// Dependency Inversion: IEmailService'e bağımlıdır (concrete'e değil).
/// Single Responsibility: Hangi event'te ne gönderileceğine karar verir, gönderimi IEmailService'e devreder.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly IEmailService _emailService;

    public NotificationService(IEmailService emailService)
    {
        _emailService = emailService;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string userName)
    {
        var body = EmailTemplates.WelcomeEmail(userName);
        await _emailService.SendEmailAsync(toEmail, "MentorUpp'a Hoş Geldiniz! 🎓", body);
    }

    public async Task SendMentorApprovalEmailAsync(string toEmail, string mentorName)
    {
        var body = EmailTemplates.MentorApprovalEmail(mentorName);
        await _emailService.SendEmailAsync(toEmail, "Mentor Başvurunuz Onaylandı! ✅", body);
    }

    public async Task SendAppointmentCreatedEmailAsync(string mentorEmail, string menteeName, DateTime startTime)
    {
        var body = EmailTemplates.AppointmentCreatedEmail(menteeName, startTime);
        await _emailService.SendEmailAsync(mentorEmail, "Yeni Randevu Talebi 📅", body);
    }

    public async Task NotifyAppointmentApprovedAsync(
        string mentorEmail,
        string menteeEmail,
        string mentorName,
        string menteeName,
        DateTime startTime)
    {
        var menteeBody = EmailTemplates.AppointmentApprovedEmail(mentorName, startTime);
        await _emailService.SendEmailAsync(menteeEmail, "Randevunuz Onaylandı! 🎉", menteeBody);

        var mentorBody = EmailTemplates.AppointmentApprovedForMentorEmail(menteeName, startTime);
        await _emailService.SendEmailAsync(mentorEmail, "Randevu talebiniz onaylandı 📅", mentorBody);
    }

    public async Task SendAppointmentCancelledEmailAsync(string toEmail, string cancelledBy, DateTime startTime)
    {
        var body = EmailTemplates.AppointmentCancelledEmail(cancelledBy, startTime);
        await _emailService.SendEmailAsync(toEmail, "Randevu İptal Edildi ❌", body);
    }

    public async Task SendAppointmentReminderEmailsAsync(
        string mentorEmail,
        string menteeEmail,
        string mentorName,
        string menteeName,
        DateTime startTime)
    {
        var mentorBody = EmailTemplates.AppointmentReminderForMentorEmail(menteeName, startTime);
        await _emailService.SendEmailAsync(mentorEmail, "Yarın randevunuz var ⏰", mentorBody);

        var menteeBody = EmailTemplates.AppointmentReminderForMenteeEmail(mentorName, startTime);
        await _emailService.SendEmailAsync(menteeEmail, "Yarın randevunuz var ⏰", menteeBody);
    }
}
