using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Journals.DTOs;

public sealed record JournalResponseDto
{
    public required long Id { get; init; }

    [JsonPropertyName("journal_type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required JournalType JournalType { get; init; }

    [JsonPropertyName("total_time")] public required decimal TotalTime { get; init; }
    [JsonPropertyName("created_at")] public required DateTime CreatedAt { get; init; }
    [JsonPropertyName("instrument_name")] public required string InstrumentName { get; init; }
    [JsonPropertyName("plan_id")] public required long PlanId { get; init; }
    [JsonPropertyName("journal_exercises")] public required List<JournalExerciseDto> JournalExercises { get; init; }
}