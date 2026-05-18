using Backend.Modules.AiAssistant.Features.Assistant.Services;

namespace Backend.Modules.AiAssistant.Features.Assistant.DTOs;

public record ChatRequest(long? SessionId, string Message, AgentType? AgentType = null);
