using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Entities;

public class Agent
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public AgentSeniority Seniority { get; set; }
    public ShiftType Shift { get; set; }
    public int MaxConcurrentChats { get; set; } = 10;
    public List<ChatSession> ActiveChats { get; set; } = new();
    public bool IsActive { get; set; } = true;
    public bool AcceptingNewChats { get; set; } = true;

    public double EfficiencyMultiplier => Seniority switch
    {
        AgentSeniority.Junior => 0.4,
        AgentSeniority.MidLevel => 0.6,
        AgentSeniority.Senior => 0.8,
        AgentSeniority.TeamLead => 0.5,
        _ => 0.4
    };

    public int EffectiveCapacity => (int)(MaxConcurrentChats * EfficiencyMultiplier);

    // Gets the current available capacity
    public int AvailableCapacity => Math.Max(0, EffectiveCapacity - ActiveChats.Count);

    // Checks if agent can accept a new chat
    public bool CanAcceptNewChat => IsActive && AcceptingNewChats && AvailableCapacity > 0;
}
