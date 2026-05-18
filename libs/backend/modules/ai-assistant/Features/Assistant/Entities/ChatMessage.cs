using Backend.Modules.AiAssistant.Features.Assistant.Services;

namespace Backend.Modules.AiAssistant.Features.Assistant.Entities;

public class ChatMessage
{
    public long Id { get; set; }
    public long SessionId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public AgentType? AgentType { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual ChatSession Session { get; set; } = null!;
}