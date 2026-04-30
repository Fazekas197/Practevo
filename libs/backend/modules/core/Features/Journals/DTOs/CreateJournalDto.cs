using System.Text.Json.Serialization;
using Backend.Modules.Core.Features.Plans.Entities;

namespace Backend.Modules.Core.Features.Journals.DTOs;

public sealed record CreateJournalDto
{
    [JsonPropertyName("plan_id")] public required long PlanId { get; init; }
    [JsonPropertyName("journal_type")] public required JournalType JournalType { get; init; }
}