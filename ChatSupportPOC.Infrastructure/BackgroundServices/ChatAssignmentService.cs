using ChatSupportPOC.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ChatSupportPOC.Infrastructure.BackgroundServices;

public class ChatAssignmentService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ChatAssignmentService> _logger;
    private readonly TimeSpan _assignmentInterval = TimeSpan.FromSeconds(5);

    public ChatAssignmentService(
        IServiceProvider serviceProvider,
        ILogger<ChatAssignmentService> logger)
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
                await ProcessQueueAsync();
                await Task.Delay(_assignmentInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing chat assignment queue");
                await Task.Delay(_assignmentInterval, stoppingToken);
            }
        }

    }

    private async Task ProcessQueueAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var queueService = scope.ServiceProvider.GetRequiredService<IQueueService>();
        var agentAssignmentService = scope.ServiceProvider.GetRequiredService<IAgentAssignmentService>();

        var nextSession = await queueService.GetNextInQueueAsync();
        if (nextSession == null) return;

        var availableAgent = await agentAssignmentService.FindAvailableAgentAsync();
        if (availableAgent == null) return;

        var assigned = await agentAssignmentService.AssignChatToAgentAsync(nextSession, availableAgent);
        if (assigned)
        {
            _logger.LogInformation("Assigned chat session {SessionId} to agent {AgentName}", 
                nextSession.Id, availableAgent.Name);
        }
    }
}
