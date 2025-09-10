using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Infrastructure.Repositories;

public class AgentRepository : InMemoryRepository<Agent>, IAgentRepository
{
    protected override Guid GetEntityId(Agent entity) => entity.Id;

    public Task<IEnumerable<Agent>> GetByShiftAsync(ShiftType shift)
    {
        var agents = _items.Values.Where(a => a.Shift == shift);
        return Task.FromResult(agents);
    }

    public Task<IEnumerable<Agent>> GetBySeniorityAsync(AgentSeniority seniority)
    {
        var agents = _items.Values.Where(a => a.Seniority == seniority);
        return Task.FromResult(agents);
    }

    public Task<IEnumerable<Agent>> GetActiveAgentsAsync()
    {
        var agents = _items.Values.Where(a => a.IsActive);
        return Task.FromResult(agents);
    }

    public Task<IEnumerable<Agent>> GetAvailableAgentsAsync()
    {
        var agents = _items.Values.Where(a => a.CanAcceptNewChat);
        return Task.FromResult(agents);
    }

    public Task<Agent?> GetAgentWithLeastChatsAsync(AgentSeniority seniority)
    {
        var agent = _items.Values
            .Where(a => a.Seniority == seniority && a.CanAcceptNewChat)
            .OrderBy(a => a.ActiveChats.Count)
            .FirstOrDefault();
            
        return Task.FromResult(agent);
    }
}
