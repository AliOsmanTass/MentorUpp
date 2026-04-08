using Domain.Repositories;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Zamanlanmış randevu hatırlatmaları (ör. randevudan ~24 saat önce).
/// Hosted service: uygulama ömrü boyunca periyodik çalışır; scoped repository için scope kullanır (DIP).
/// </summary>
public class AppointmentReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AppointmentReminderBackgroundService> _logger;

    private static readonly TimeSpan PollInterval = TimeSpan.FromHours(1);
    private static readonly TimeSpan ReminderLeadTime = TimeSpan.FromHours(24);
    private static readonly TimeSpan WindowTolerance = TimeSpan.FromMinutes(30);

    public AppointmentReminderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AppointmentReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IAppointmentRepository>();
                var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

                var utcNow = DateTime.UtcNow;
                var pending = await repo.GetApprovedPendingRemindersAsync(utcNow, ReminderLeadTime, WindowTolerance);

                foreach (var appointment in pending)
                {
                    try
                    {
                        if (appointment.Mentor?.User is null || appointment.Mentee is null || appointment.Slot is null)
                            continue;

                        await notifications.SendAppointmentReminderEmailsAsync(
                            appointment.Mentor.User.Email,
                            appointment.Mentee.Email,
                            appointment.Mentor.User.Name,
                            appointment.Mentee.Name,
                            appointment.Slot.StartTime);

                        appointment.ReminderSent = true;
                        await repo.UpdateAsync(appointment);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Hatırlatma gönderilemedi: {AppointmentId}", appointment.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu hatırlatma döngüsü hata verdi.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}
