using System;

namespace Backend.Modules.AiAssistant.Features.Assistant.Entities;

public class UserAiQuota
{
    public Guid UserId { get; set; }
    public int MessagesUsed { get; set; }
    public int TokensUsed { get; set; }
    public DateTime WindowStart { get; set; }
    public DateTime UpdatedAt { get; set; }
}
