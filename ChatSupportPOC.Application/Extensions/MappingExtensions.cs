using ChatSupportPOC.Application.DTOs;
using ChatSupportPOC.Domain.Entities;

namespace ChatSupportPOC.Application.Extensions;

public static class MappingExtensions
{
    public static ChatSessionResponse ToResponse(this ChatSession session, int queuePosition = 0)
    {
        return new ChatSessionResponse
        {
            Id = session.Id,
            UserId = session.UserId,
            Status = session.Status,
            CreatedAt = session.CreatedAt,
            AssignedAt = session.AssignedAt,
            LastPolledAt = session.LastPolledAt,
            AssignedAgentId = session.AssignedAgentId,
            AssignedAgentName = session.AssignedAgent?.Name,
            Subject = session.Subject,
            QueuePosition = queuePosition,
            Message = GetStatusMessage(session)
        };
    }

    public static AgentStatusResponse ToResponse(this Agent agent, string teamName = "")
    {
        return new AgentStatusResponse
        {
            Id = agent.Id,
            Name = agent.Name,
            Seniority = agent.Seniority,
            Shift = agent.Shift,
            EffectiveCapacity = agent.EffectiveCapacity,
            ActiveChats = agent.ActiveChats.Count,
            AvailableCapacity = agent.AvailableCapacity,
            IsActive = agent.IsActive,
            AcceptingNewChats = agent.AcceptingNewChats,
            TeamName = teamName
        };
    }

    private static string GetStatusMessage(ChatSession session)
    {
        return session.Status switch
        {
            Domain.Enums.SessionStatus.Queued => "Your request is in queue. Please wait for agent",
            Domain.Enums.SessionStatus.Assigned => $"You have been assigned to agent {session.AssignedAgent?.Name}",
            Domain.Enums.SessionStatus.Active => "Chat is active. An agent is handling your request",
            Domain.Enums.SessionStatus.Inactive => "Session is inactive due to no polling activity",
            Domain.Enums.SessionStatus.Completed => "Chat session has been completed",
            Domain.Enums.SessionStatus.Rejected => "Request rejected due to queue being full",
            _ => "Unknown status."
        };
    }
}
