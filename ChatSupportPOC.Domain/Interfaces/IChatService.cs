using ChatSupportPOC.Domain.Entities;

namespace ChatSupportPOC.Domain.Interfaces;

public interface IChatService
{
    Task<ChatSession> StartChatSessionAsync(string userId, string? subject = null);
    Task<ChatSession?> GetSessionStatusAsync(Guid sessionId);
    Task<ChatSession?> PollSessionAsync(Guid sessionId);
    Task<bool> CompleteChatSessionAsync(Guid sessionId);
    Task<IEnumerable<ChatSession>> GetQueueStatusAsync();
}
