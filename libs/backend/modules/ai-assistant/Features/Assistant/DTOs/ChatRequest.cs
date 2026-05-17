namespace Backend.Modules.AiAssistant.Features.Assistant.DTOs;

public record ChatRequest(long? SessionId, string Message);
