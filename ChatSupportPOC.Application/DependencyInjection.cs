using ChatSupportPOC.Application.Services;
using ChatSupportPOC.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace ChatSupportPOC.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register application services
        services.AddScoped<IChatService, ChatService>();
        services.AddScoped<IQueueService, QueueService>();
        services.AddScoped<IAgentAssignmentService, AgentAssignmentService>();
        services.AddScoped<IShiftService, ShiftService>();
        
        return services;
    }
}
