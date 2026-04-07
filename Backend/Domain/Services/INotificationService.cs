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
    Task SendAppointmentApprovedEmailAsync(string menteeEmail, string mentorName, DateTime startTime);
    Task SendAppointmentCancelledEmailAsync(string toEmail, string cancelledBy, DateTime startTime);
}
