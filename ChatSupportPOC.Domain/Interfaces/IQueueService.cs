using ChatSupportPOC.Domain.Entities;

namespace ChatSupportPOC.Domain.Interfaces;

public interface IQueueService
{
    Task<bool> CanAcceptNewChatAsync();
    Task AddToQueueAsync(ChatSession session);
    Task<ChatSession?> GetNextInQueueAsync();
    Task RemoveFromQueueAsync(Guid sessionId);
    Task<int> GetQueueLengthAsync();
    Task<int> GetMaxQueueSizeAsync();
    Task<bool> IsOverflowTeamActiveAsync();
}
