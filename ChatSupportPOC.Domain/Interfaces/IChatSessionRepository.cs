using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Interfaces;

public interface IChatSessionRepository : IRepository<ChatSession>
{
    Task<IEnumerable<ChatSession>> GetByStatusAsync(SessionStatus status);
    Task<IEnumerable<ChatSession>> GetQueuedSessionsAsync();
    Task<IEnumerable<ChatSession>> GetActiveSessionsAsync();
    Task<IEnumerable<ChatSession>> GetInactiveSessionsAsync();
    Task<IEnumerable<ChatSession>> GetByAgentIdAsync(Guid agentId);
    Task<int> GetQueueLengthAsync();
}
