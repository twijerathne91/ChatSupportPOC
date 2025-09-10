using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Application.Services;

public class AgentAssignmentService : IAgentAssignmentService
{
    private readonly IAgentRepository _agentRepository;
    private readonly IShiftService _shiftService;
    private readonly ITeamRepository _teamRepository;
    private readonly IQueueService _queueService;

    public AgentAssignmentService(
        IAgentRepository agentRepository,
        IShiftService shiftService,
        ITeamRepository teamRepository,
        IQueueService queueService)
    {
        _agentRepository = agentRepository;
        _shiftService = shiftService;
        _teamRepository = teamRepository;
        _queueService = queueService;
    }

    public async Task<Agent?> FindAvailableAgentAsync()
    {
        var agents = await GetAgentsByPriorityAsync();
        
        foreach (var seniorityGroup in agents.GroupBy(a => a.Seniority).OrderBy(g => (int)g.Key))
        {
            var availableInGroup = seniorityGroup.Where(a => a.CanAcceptNewChat).ToList();
            
            if (availableInGroup.Any())
            {
                return availableInGroup.OrderBy(a => a.ActiveChats.Count).First();
            }
        }

        return null;
    }

    public async Task<bool> AssignChatToAgentAsync(ChatSession session, Agent agent)
    {
        if (!agent.CanAcceptNewChat)
            return false;

        // Assign session to agent
        session.AssignToAgent(agent);
        agent.ActiveChats.Add(session);

        // Update both entities
        await _agentRepository.UpdateAsync(agent);
        
        return true;
    }

    public async Task ReleaseChatFromAgentAsync(Guid sessionId)
    {
        var agents = await _agentRepository.GetActiveAgentsAsync();
        
        foreach (var agent in agents)
        {
            var chatToRemove = agent.ActiveChats.FirstOrDefault(c => c.Id == sessionId);
            if (chatToRemove != null)
            {
                agent.ActiveChats.Remove(chatToRemove);
                await _agentRepository.UpdateAsync(agent);
                break;
            }
        }
    }

    public async Task<IEnumerable<Agent>> GetAgentsByPriorityAsync()
    {
        var activeTeams = await _shiftService.GetActiveTeamsAsync();
        var allAgents = new List<Agent>();

        foreach (var team in activeTeams)
        {
            allAgents.AddRange(team.Agents.Where(a => a.IsActive));
        }

        // Check if overflow team should be included
        if (await _queueService.IsOverflowTeamActiveAsync())
        {
            var overflowTeam = await _teamRepository.GetOverflowTeamAsync();
            if (overflowTeam != null)
            {
                allAgents.AddRange(overflowTeam.Agents.Where(a => a.IsActive));
            }
        }

        // Return ordered by priority: Junior -> Mid-Level -> Senior -> Team Lead
        return allAgents.OrderBy(a => (int)a.Seniority);
    }
}
