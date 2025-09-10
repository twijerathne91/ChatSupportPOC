using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Infrastructure.Repositories;

public class ChatSessionRepository : InMemoryRepository<ChatSession>, IChatSessionRepository
{
    protected override Guid GetEntityId(ChatSession entity) => entity.Id;

    public Task<IEnumerable<ChatSession>> GetByStatusAsync(SessionStatus status)
    {
        var sessions = _items.Values.Where(s => s.Status == status);
        return Task.FromResult(sessions);
    }

    public Task<IEnumerable<ChatSession>> GetQueuedSessionsAsync()
    {
        return GetByStatusAsync(SessionStatus.Queued);
    }

    public Task<IEnumerable<ChatSession>> GetActiveSessionsAsync()
    {
        var activeSessions = _items.Values.Where(s => 
            s.Status == SessionStatus.Active || 
            s.Status == SessionStatus.Assigned);
        return Task.FromResult(activeSessions);
    }

    public Task<IEnumerable<ChatSession>> GetInactiveSessionsAsync()
    {
        return GetByStatusAsync(SessionStatus.Inactive);
    }

    public Task<IEnumerable<ChatSession>> GetByAgentIdAsync(Guid agentId)
    {
        var sessions = _items.Values.Where(s => s.AssignedAgentId == agentId);
        return Task.FromResult(sessions);
    }

    public Task<int> GetQueueLengthAsync()
    {
        var queueLength = _items.Values.Count(s => s.Status == SessionStatus.Queued);
        return Task.FromResult(queueLength);
    }
}
