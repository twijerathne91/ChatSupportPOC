using ChatSupportPOC.Application.DTOs;
using ChatSupportPOC.Application.Extensions;
using ChatSupportPOC.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupportPOC.Api.Controllers;

/// <summary>
/// Controller for queue management and monitoring
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class QueueController : ControllerBase
{
    private readonly IQueueService _queueService;
    private readonly IChatService _chatService;
    private readonly IAgentAssignmentService _agentAssignmentService;
    private readonly IShiftService _shiftService;
    private readonly ITeamRepository _teamRepository;
    private readonly ILogger<QueueController> _logger;

    public QueueController(
        IQueueService queueService,
        IChatService chatService,
        IAgentAssignmentService agentAssignmentService,
        IShiftService shiftService,
        ITeamRepository teamRepository,
        ILogger<QueueController> logger)
    {
        _queueService = queueService;
        _chatService = chatService;
        _agentAssignmentService = agentAssignmentService;
        _shiftService = shiftService;
        _teamRepository = teamRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get current queue status and agent information
    /// </summary>
    /// <returns>Queue status with agents and sessions</returns>
    [HttpGet]
    public async Task<ActionResult<QueueStatusResponse>> GetQueueStatus()
    {
        try
        {
            var queuedSessions = await _chatService.GetQueueStatusAsync();
            var activeTeams = await _shiftService.GetActiveTeamsAsync();
            var overflowTeam = await _teamRepository.GetOverflowTeamAsync();
            var shouldActivateOverflow = await _queueService.IsOverflowTeamActiveAsync();

            var response = new QueueStatusResponse
            {
                CurrentQueueLength = await _queueService.GetQueueLengthAsync(),
                MaxQueueSize = await _queueService.GetMaxQueueSizeAsync(),
                OverflowTeamActive = shouldActivateOverflow
            };

            // Add queued sessions
            response.QueuedSessions = queuedSessions
                .Select((session, index) => session.ToResponse(index + 1))
                .ToList();

            // Add active agents from all teams
            var allAgents = new List<AgentStatusResponse>();
            foreach (var team in activeTeams)
            {
                var teamAgents = team.Agents
                    .Where(a => a.IsActive)
                    .Select(a => a.ToResponse(team.Name))
                    .ToList();
                
                allAgents.AddRange(teamAgents);
                response.TotalCapacity += team.TotalCapacity;
                response.AvailableCapacity += team.AvailableCapacity;
            }

            // Include overflow team if active
            if (shouldActivateOverflow && overflowTeam != null)
            {
                var overflowAgents = overflowTeam.Agents
                    .Where(a => a.IsActive)
                    .Select(a => a.ToResponse(overflowTeam.Name))
                    .ToList();
                
                allAgents.AddRange(overflowAgents);
                response.TotalCapacity += overflowTeam.TotalCapacity;
                response.AvailableCapacity += overflowTeam.AvailableCapacity;
            }

            response.ActiveAgents = allAgents;
            response.TotalActiveAgents = allAgents.Count;

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting queue status");
            return StatusCode(500, "An error occurred while retrieving queue status");
        }
    }

    /// <summary>
    /// Get queue statistics
    /// </summary>
    /// <returns>Queue statistics</returns>
    [HttpGet("stats")]
    public async Task<ActionResult> GetQueueStats()
    {
        try
        {
            var currentShift = await _shiftService.GetCurrentShiftAsync();
            var isOfficeHours = await _shiftService.IsOfficeHoursAsync();
            var shouldActivateOverflow = await _queueService.IsOverflowTeamActiveAsync();

            var stats = new
            {
                CurrentShift = currentShift.ToString(),
                IsOfficeHours = isOfficeHours,
                OverflowTeamActive = shouldActivateOverflow,
                QueueLength = await _queueService.GetQueueLengthAsync(),
                MaxQueueSize = await _queueService.GetMaxQueueSizeAsync(),
                CanAcceptNewChats = await _queueService.CanAcceptNewChatAsync()
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting queue statistics");
            return StatusCode(500, "An error occurred while retrieving queue statistics");
        }
    }

}
