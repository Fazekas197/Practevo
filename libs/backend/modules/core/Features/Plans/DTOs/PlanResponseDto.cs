using System.Text.Json.Serialization;
using Backend.Modules.Core.Features.Exercises.DTOs;

namespace Backend.Modules.Core.Features.Plans.DTOs;

public sealed record PlanResponseDto
{
    public required long Id { get; init; }
    [JsonPropertyName("start_date")] public required DateTime StartDate { get; init; }
    [JsonPropertyName("end_date")] public DateTime? EndDate { get; init; }
    [JsonPropertyName("finish_date")] public DateTime? FinishDate { get; init; }
    [JsonPropertyName("is_completed")] public required bool IsCompleted { get; init; }
    public required List<StudyAreaResponseDto> StudyAreas { get; init; }
    public required InstrumentResponseDto Instrument { get; init; }
    public required List<PlanObjectiveResponseDto> Objectives { get; init; }
}

public sealed record InstrumentResponseDto
{
    public required long Id { get; init; }
    public required string Name { get; init; }
}

public sealed record PlanObjectiveResponseDto
{
    public required long Id { get; init; }
    public required string Objective { get; init; }
    [JsonPropertyName("is_completed")] public required bool IsCompleted { get; init; }
}