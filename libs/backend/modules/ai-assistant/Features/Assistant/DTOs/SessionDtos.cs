using Backend.Modules.AiAssistant.Features.Assistant.Services;

namespace Backend.Modules.AiAssistant.Features.Assistant.DTOs;

public record SessionDto(long Id, string Title, DateTime CreatedAt, List<MessageDto> Messages);

public record MessageDto(long Id, string Message, string Role, AgentType? AgentType, DateTime CreatedAt);
