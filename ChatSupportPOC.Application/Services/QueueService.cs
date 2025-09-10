using ChatSupportPOC.Domain.Entities;
using ChatSupportPOC.Domain.Interfaces;

namespace ChatSupportPOC.Application.Services;

public class QueueService : IQueueService
{
    private readonly IChatSessionRepository _chatSessionRepository;
    private readonly IShiftService _shiftService;
    private readonly ITeamRepository _teamRepository;

    public QueueService(
        IChatSessionRepository chatSessionRepository,
        IShiftService shiftService,
        ITeamRepository teamRepository)
    {
        _chatSessionRepository = chatSessionRepository;
        _shiftService = shiftService;
        _teamRepository = teamRepository;
    }

    public async Task<bool> CanAcceptNewChatAsync()
    {
        var currentQueueLength = await GetQueueLengthAsync();
        var maxQueueSize = await GetMaxQueueSizeAsync();
        
        return currentQueueLength < maxQueueSize;
    }

    public async Task AddToQueueAsync(ChatSession session)
    {
        await Task.CompletedTask;
    }

    public async Task<ChatSession?> GetNextInQueueAsync()
    {
        var queuedSessions = await _chatSessionRepository.GetQueuedSessionsAsync();
        return queuedSessions.OrderBy(s => s.CreatedAt).FirstOrDefault();
    }

    public async Task RemoveFromQueueAsync(Guid sessionId)
    {
        var session = await _chatSessionRepository.GetByIdAsync(sessionId);
        if (session != null)
        {
            await Task.CompletedTask;
        }
    }

    public async Task<int> GetQueueLengthAsync()
    {
        return await _chatSessionRepository.GetQueueLengthAsync();
    }

    public async Task<int> GetMaxQueueSizeAsync()
    {
        var activeTeams = await _shiftService.GetActiveTeamsAsync();
        var totalCapacity = activeTeams.Sum(t => t.TotalCapacity);
        
        // Check if we should activate overflow team
        if (await ShouldActivateOverflowTeamAsync())
        {
            var overflowTeam = await _teamRepository.GetOverflowTeamAsync();
            if (overflowTeam != null)
            {
                totalCapacity += overflowTeam.TotalCapacity;
            }
        }
        
        return (int)(totalCapacity * 1.5);
    }

    private async Task<bool> ShouldActivateOverflowTeamAsync()
    {
        // Only activate overflow during office hours
        if (!await _shiftService.IsOfficeHoursAsync())
            return false;

        var queueLength = await GetQueueLengthAsync();
        var maxQueueSizeWithoutOverflow = await GetMaxQueueSizeWithoutOverflowAsync();
        
        return queueLength >= maxQueueSizeWithoutOverflow;
    }

    private async Task<int> GetMaxQueueSizeWithoutOverflowAsync()
    {
        var activeTeams = await _shiftService.GetActiveTeamsAsync();
        var totalCapacity = activeTeams.Sum(t => t.TotalCapacity);
        
        return (int)(totalCapacity * 1.5);
    }

    public async Task<bool> IsOverflowTeamActiveAsync()
    {
        return await ShouldActivateOverflowTeamAsync();
    }
}
