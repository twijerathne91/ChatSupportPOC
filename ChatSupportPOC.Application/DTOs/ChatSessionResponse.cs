using ChatSupportPOC.Domain.Enums;

namespace ChatSupportPOC.Application.DTOs;

public class ChatSessionResponse
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public SessionStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime LastPolledAt { get; set; }
    public Guid? AssignedAgentId { get; set; }
    public string? AssignedAgentName { get; set; }
    public string? Subject { get; set; }
    public int QueuePosition { get; set; }
    public string? Message { get; set; }
}
