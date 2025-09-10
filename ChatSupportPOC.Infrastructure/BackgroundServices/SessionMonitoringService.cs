using ChatSupportPOC.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ChatSupportPOC.Infrastructure.BackgroundServices;

public class SessionMonitoringService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SessionMonitoringService> _logger;
    private readonly TimeSpan _monitoringInterval = TimeSpan.FromSeconds(30); // Check every 30 seconds

    public SessionMonitoringService(
        IServiceProvider serviceProvider,
        ILogger<SessionMonitoringService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await MonitorSessionsAsync();
                await Task.Delay(_monitoringInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while monitoring sessions");
                await Task.Delay(_monitoringInterval, stoppingToken);
            }
        }

        _logger.LogInformation("Session Monitoring Service stopped.");
    }

    private async Task MonitorSessionsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var chatSessionRepository = scope.ServiceProvider.GetRequiredService<IChatSessionRepository>();

        var activeSessions = await chatSessionRepository.GetActiveSessionsAsync();
        var now = DateTime.UtcNow;

        foreach (var session in activeSessions)
        {
            var timeSinceLastPoll = now - session.LastPolledAt;
            
            if (timeSinceLastPoll > TimeSpan.FromSeconds(1))
            {
                session.RecordMissedPoll();
                await chatSessionRepository.UpdateAsync(session);
                
                if (session.IsInactive)
                {
                    _logger.LogWarning("Session {SessionId} marked as inactive due to missed polls", session.Id);
                }
            }
        }
    }
}
