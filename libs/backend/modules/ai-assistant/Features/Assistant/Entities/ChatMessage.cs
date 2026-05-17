namespace Backend.Modules.AiAssistant.Features.Assistant.Entities;

public class ChatMessage
{
    public long Id { get; set; }
    public long SessionId { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsQuestion { get; set; }
    public DateTime CreatedAt { get; set; }

    public virtual ChatSession Session { get; set; } = null!;
}