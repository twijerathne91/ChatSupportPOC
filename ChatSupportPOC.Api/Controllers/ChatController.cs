using ChatSupportPOC.Application.DTOs;
using ChatSupportPOC.Application.Extensions;
using ChatSupportPOC.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChatSupportPOC.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IChatService chatService, ILogger<ChatController> logger)
    {
        _chatService = chatService;
        _logger = logger;
    }

    /// <summary>
    /// Start a new chat session
    /// </summary>
    /// <param name="request">Chat start request</param>
    /// <returns>Chat session details</returns>
    [HttpPost("start")]
    public async Task<ActionResult<ChatSessionResponse>> StartChat([FromBody] StartChatRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.UserId))
            {
                return BadRequest("UserId is required");
            }

            var session = await _chatService.StartChatSessionAsync(request.UserId, request.Subject);

            var response = session.ToResponse();

            _logger.LogInformation("Chat session {SessionId} created with status {Status}", 
                session.Id, session.Status);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error starting chat session for user {UserId}", request.UserId);
            return StatusCode(500, "An error occurred while starting the chat session");
        }
    }

    /// <summary>
    /// Get chat session status
    /// </summary>
    /// <param name="id">Session ID</param>
    /// <returns>Chat session status</returns>
    [HttpGet("status/{id:guid}")]
    public async Task<ActionResult<ChatSessionResponse>> GetSessionStatus(Guid id)
    {
        try
        {
            var session = await _chatService.PollSessionAsync(id);
            
            if (session == null)
            {
                return NotFound($"Chat session {id} not found");
            }

            var response = session.ToResponse();
            
            _logger.LogDebug("Session {SessionId} polled, status: {Status}", id, session.Status);

            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting status for session {SessionId}", id);
            return StatusCode(500, "An error occurred while retrieving session status");
        }
    }

    /// <summary>
    /// Complete a chat session
    /// </summary>
    /// <param name="id">Session ID</param>
    /// <returns>Success status</returns>
    [HttpPost("complete/{id:guid}")]
    public async Task<ActionResult> CompleteSession(Guid id)
    {
        try
        {
            var result = await _chatService.CompleteChatSessionAsync(id);
            
            if (!result)
            {
                return NotFound($"Chat session {id} not found");
            }

            _logger.LogInformation("Chat session {SessionId} completed", id);
            return Ok(new { message = "Chat session completed successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error completing session {SessionId}", id);
            return StatusCode(500, "An error occurred while completing the chat session");
        }
    }
}
