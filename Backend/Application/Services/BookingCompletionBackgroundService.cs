using Domain.Enums;
using Domain.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Application.Services;

/// <summary>
/// Onaylanan ve bitis zamani gecmis rezervasyonlari tamamlanmis olarak isaretler.
/// Hosted service: uygulama boyunca periyodik calisir; scoped repository icin scope kullanir.
/// </summary>
public class BookingCompletionBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingCompletionBackgroundService> _logger;

    private static readonly TimeSpan PollInterval = TimeSpan.FromMinutes(30);

    public BookingCompletionBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<BookingCompletionBackgroundService> logger)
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
                var repo = scope.ServiceProvider.GetRequiredService<IBookingRepository>();

                var utcNow = DateTime.UtcNow;
                var completed = await repo.GetApprovedEndedAsync(utcNow);

                foreach (var booking in completed)
                {
                    try
                    {
                        booking.Status = BookingStatus.Completed;
                        await repo.UpdateAsync(booking);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Rezervasyon tamamlanamadi: {BookingId}", booking.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Rezervasyon tamamlama dongusu hata verdi.");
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
