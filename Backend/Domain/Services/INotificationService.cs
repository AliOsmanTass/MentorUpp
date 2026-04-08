namespace Domain.Services;

/// <summary>
/// Yüksek seviye bildirim sözleşmesi.
/// Platform event'lerine göre uygun emaili hazırlar ve gönderir.
/// Interface Segregation: Email gönderme (IEmailService) ve bildirim kararları (INotificationService) ayrı.
/// </summary>
public interface INotificationService
{
    Task SendWelcomeEmailAsync(string toEmail, string userName);
    Task SendMentorApprovalEmailAsync(string toEmail, string mentorName);
    Task SendAppointmentCreatedEmailAsync(string mentorEmail, string menteeName, DateTime startTime);

    /// <summary>
    /// Randevu onaylandığında hem mentee hem mentora bildirim gönderir.
    /// </summary>
    Task NotifyAppointmentApprovedAsync(string mentorEmail, string menteeEmail, string mentorName, string menteeName, DateTime startTime);

    Task SendAppointmentCancelledEmailAsync(string toEmail, string cancelledBy, DateTime startTime);

    /// <summary>
    /// Randevudan önce (ör. 24 saat) hem mentora hem mentee'ye hatırlatma gönderir.
    /// </summary>
    Task SendAppointmentReminderEmailsAsync(string mentorEmail, string menteeEmail, string mentorName, string menteeName, DateTime startTime);
}
