namespace Domain.Services;

/// <summary>
/// Düşük seviye email gönderme sözleşmesi.
/// Single Responsibility: Sadece email gönderir, içerik hazırlamaz.
/// </summary>
public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string body);
}
