using ChatSupportPOC.Domain.Entities;

namespace ChatSupportPOC.Domain.Interfaces;

public interface IAgentAssignmentService
{
    Task<Agent?> FindAvailableAgentAsync();
    Task<bool> AssignChatToAgentAsync(ChatSession session, Agent agent);
    Task ReleaseChatFromAgentAsync(Guid sessionId);
    Task<IEnumerable<Agent>> GetAgentsByPriorityAsync();
}
