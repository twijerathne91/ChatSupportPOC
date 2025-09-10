namespace ChatSupportPOC.Application.DTOs;

public class QueueStatusResponse
{
    public int CurrentQueueLength { get; set; }
    public int MaxQueueSize { get; set; }
    public int TotalActiveAgents { get; set; }
    public int TotalCapacity { get; set; }
    public int AvailableCapacity { get; set; }
    public bool OverflowTeamActive { get; set; }
    public List<ChatSessionResponse> QueuedSessions { get; set; } = new();
    public List<AgentStatusResponse> ActiveAgents { get; set; } = new();
}
