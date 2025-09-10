using ChatSupportPOC.Domain.Interfaces;
using ChatSupportPOC.Infrastructure.BackgroundServices;
using ChatSupportPOC.Infrastructure.Data;
using ChatSupportPOC.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ChatSupportPOC.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IChatSessionRepository, ChatSessionRepository>();
        services.AddSingleton<IAgentRepository, AgentRepository>();
        services.AddSingleton<ITeamRepository, TeamRepository>();
        services.AddScoped<DataSeeder>();
        services.AddHostedService<SessionMonitoringService>();
        services.AddHostedService<ChatAssignmentService>();

        return services;
    }
}
