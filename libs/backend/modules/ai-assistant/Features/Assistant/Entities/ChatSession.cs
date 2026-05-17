namespace Backend.Modules.AiAssistant.Features.Assistant.Entities;

public class ChatSession
{
    public long Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}