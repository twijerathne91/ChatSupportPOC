using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Interfaces;


public interface IAgentRepository : IRepository<Agent>
{
    Task<IEnumerable<Agent>> GetByShiftAsync(ShiftType shift);
    Task<IEnumerable<Agent>> GetBySeniorityAsync(AgentSeniority seniority);
    Task<IEnumerable<Agent>> GetActiveAgentsAsync();
    Task<IEnumerable<Agent>> GetAvailableAgentsAsync();
    Task<Agent?> GetAgentWithLeastChatsAsync(AgentSeniority seniority);
}
