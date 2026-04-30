using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Journals.DTOs;

public sealed record JournalExerciseDto
{
    public long? Id { get; init; }
    [JsonPropertyName("exercise_id")] public long? ExerciseId { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("description")] public string? Description { get; init; }
    [JsonPropertyName("study_time")] public required decimal StudyTime { get; init; }
    [JsonPropertyName("bpm")] public required decimal Bpm { get; init; }
    [JsonPropertyName("notes")] public string? Notes { get; init; }
}