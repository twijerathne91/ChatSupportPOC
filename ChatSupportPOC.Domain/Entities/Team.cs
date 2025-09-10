using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Entities;

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public TeamType Type { get; set; }
    public List<Agent> Agents { get; set; } = new();
    public ShiftType Shift { get; set; }
    public bool IsActive { get; set; } = true;

    public int TotalCapacity => Agents
        .Where(a => a.IsActive)
        .Sum(a => a.EffectiveCapacity);

    public int AvailableCapacity => Agents
        .Where(a => a.IsActive && a.AcceptingNewChats)
        .Sum(a => a.AvailableCapacity);


    public List<Agent> GetAvailableAgentsByPriority()
    {
        return Agents
            .Where(a => a.CanAcceptNewChat)
            .OrderBy(a => (int)a.Seniority) 
            .ToList();
    }


    public int MaxQueueSize => (int)(TotalCapacity * 1.5);


    public void EndShift()
    {
        foreach (var agent in Agents)
        {
            agent.AcceptingNewChats = false;
        }
    }

    /// <summary>
    public void StartShift()
    {
        foreach (var agent in Agents.Where(a => a.IsActive))
        {
            agent.AcceptingNewChats = true;
        }
    }
}
