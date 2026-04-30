using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Exercises.DTOs;

public sealed record ExerciseResponseDto
{
    public required long Id { get; init; }

    [JsonPropertyName("created_at")] public required DateTime CreatedAt { get; init; }

    public required string Name { get; init; }
    public string? Description { get; init; }

    public List<ExerciseStepDto> Steps { get; init; } = [];

    [JsonPropertyName("exercise_tips")] public List<ExerciseTipResponseDto> ExerciseTips { get; init; } = [];

    [JsonPropertyName("study_area")] public StudyAreaResponseDto? StudyArea { get; init; }
}

public sealed record ExerciseTipResponseDto
{
    [JsonPropertyName("order_nr")] public required long OrderNr { get; init; }

    public required string Content { get; init; }
}

public sealed record StudyAreaResponseDto
{
    public required long Id { get; init; }
    public required string Name { get; init; }
}