using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Enums;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Application.Services;

public class ChatService : IChatService
{
    private readonly IChatSessionRepository _chatSessionRepository;
    private readonly IQueueService _queueService;
    private readonly IAgentAssignmentService _agentAssignmentService;

    public ChatService(
        IChatSessionRepository chatSessionRepository,
        IQueueService queueService,
        IAgentAssignmentService agentAssignmentService)
    {
        _chatSessionRepository = chatSessionRepository;
        _queueService = queueService;
        _agentAssignmentService = agentAssignmentService;
    }

    public async Task<ChatSession> StartChatSessionAsync(string userId, string? subject = null)
    {
        // Check if queue can accept new chat
        if (!await _queueService.CanAcceptNewChatAsync())
        {
            var rejectedSession = new ChatSession
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Subject = subject,
                Status = SessionStatus.Rejected,
                CreatedAt = DateTime.UtcNow,
                LastPolledAt = DateTime.UtcNow
            };
            
            return await _chatSessionRepository.AddAsync(rejectedSession);
        }

        // Create new chat session
        var session = new ChatSession
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Subject = subject,
            Status = SessionStatus.Queued,
            CreatedAt = DateTime.UtcNow,
            LastPolledAt = DateTime.UtcNow
        };

        session = await _chatSessionRepository.AddAsync(session);
        await _queueService.AddToQueueAsync(session);

        var availableAgent = await _agentAssignmentService.FindAvailableAgentAsync();
        if (availableAgent != null)
        {
            await _agentAssignmentService.AssignChatToAgentAsync(session, availableAgent);
        }

        return session;
    }

    public async Task<ChatSession?> GetSessionStatusAsync(Guid sessionId)
    {
        return await _chatSessionRepository.GetByIdAsync(sessionId);
    }

    public async Task<ChatSession?> PollSessionAsync(Guid sessionId)
    {
        var session = await _chatSessionRepository.GetByIdAsync(sessionId);
        if (session == null) return null;

        session.RecordPoll();
        return await _chatSessionRepository.UpdateAsync(session);
    }

    public async Task<bool> CompleteChatSessionAsync(Guid sessionId)
    {
        var session = await _chatSessionRepository.GetByIdAsync(sessionId);
        if (session == null) return false;

        // Complete the session
        session.Complete();
        
        // Release from agent if assigned
        if (session.AssignedAgentId.HasValue)
        {
            await _agentAssignmentService.ReleaseChatFromAgentAsync(sessionId);
        }

        await _chatSessionRepository.UpdateAsync(session);
        return true;
    }

    public async Task<IEnumerable<ChatSession>> GetQueueStatusAsync()
    {
        return await _chatSessionRepository.GetQueuedSessionsAsync();
    }
}
