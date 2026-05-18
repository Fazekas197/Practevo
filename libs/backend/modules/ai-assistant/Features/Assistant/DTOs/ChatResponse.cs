using Backend.Modules.AiAssistant.Features.Assistant.Services;

namespace Backend.Modules.AiAssistant.Features.Assistant.DTOs;

public record ChatResponse(long SessionId, string Response, AgentType AgentType);
