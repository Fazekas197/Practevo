using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Exercises.DTOs;

public sealed record CreateExerciseDto
{
    public required string Name { get; init; }
    public required long StudyAreaId { get; init; }
    public string? Description { get; init; }
    public List<ExerciseStepDto> Steps { get; init; } = [];
    public List<string> Tips { get; init; } = [];
}

public sealed record ExerciseStepDto
{
    public required string Content { get; init; }

    // .NET will automatically map "order_number" from JSON to this PascalCase property
    [JsonPropertyName("order_number")] public required int OrderNumber { get; init; }

    [JsonPropertyName("sub_steps")] public List<SubStepDto>? SubSteps { get; init; }
}

public sealed record SubStepDto
{
    public required string Content { get; init; }

    [JsonPropertyName("order_number")] public required int OrderNumber { get; init; }
}