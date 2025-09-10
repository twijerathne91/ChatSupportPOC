namespace ChatSupportPOC.Application.DTOs;

public class StartChatRequest
{
    public string UserId { get; set; }
    public string? Subject { get; set; }
}
