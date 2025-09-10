using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Domain.Entities;

public class ChatSession
{
    public Guid Id { get; set; }
    public string UserId { get; set; }
    public SessionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime LastPolledAt { get; set; }
    public Guid? AssignedAgentId { get; set; }
    public Agent? AssignedAgent { get; set; }
    public int MissedPolls { get; set; } = 0;
    public string? Subject { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsInactive => MissedPolls >= 3;

    public void RecordPoll()
    {
        LastPolledAt = DateTime.UtcNow;
        MissedPolls = 0;
        
        if (Status == SessionStatus.Inactive)
        {
            Status = SessionStatus.Active;
        }
    }


    public void RecordMissedPoll()
    {
        MissedPolls++;
        
        if (IsInactive && Status == SessionStatus.Active)
        {
            Status = SessionStatus.Inactive;
        }
    }

    public void AssignToAgent(Agent agent)
    {
        AssignedAgentId = agent.Id;
        AssignedAgent = agent;
        AssignedAt = DateTime.UtcNow;
        Status = SessionStatus.Assigned;
    }

    public void Complete()
    {
        Status = SessionStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }
}
