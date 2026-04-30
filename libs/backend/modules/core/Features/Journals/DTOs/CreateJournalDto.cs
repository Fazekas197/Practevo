using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Journals.DTOs;

public sealed record CreateJournalDto
{
    [JsonPropertyName("plan_id")] public required long PlanId { get; init; }

    [JsonPropertyName("journal_type")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required JournalType JournalType { get; init; }
}
