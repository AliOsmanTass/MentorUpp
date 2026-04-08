using System.Net;
using System.Net.Mail;
using Domain.Services;
using Microsoft.Extensions.Options;
using Infrastructure.Email;

namespace Application.Services;

/// <summary>
/// SMTP üzerinden email gönderen implementasyon.
/// Single Responsibility: Sadece email gönderir.
/// Liskov Substitution: IEmailService interface'ini implemente eder,
/// ileride SendGrid/Mailgun gibi bir servisle değiştirilebilir.
/// </summary>
public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public EmailService(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            Credentials = new NetworkCredential(_settings.Username, _settings.Password),
            EnableSsl = _settings.EnableSsl
        };

        var mailMessage = new MailMessage
        {
            From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mailMessage.To.Add(toEmail);

        await client.SendMailAsync(mailMessage);
    }
}
