namespace Backend.Modules.AiAssistant.Features.Assistant.DTOs;

public record SessionDto(long Id, string Title, DateTime CreatedAt, List<MessageDto> Messages);

public record MessageDto(long Id, string Message, bool IsQuestion, DateTime CreatedAt);
