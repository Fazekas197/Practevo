using System.Text.Json.Serialization;

namespace Backend.Modules.Core.Features.Plans.DTOs;

public sealed record CreatePlanDto
{
    [JsonPropertyName("start_date")] public required DateTime StartDate { get; init; }
    [JsonPropertyName("end_date")] public required DateTime EndDate { get; init; }
    public required List<string> Objectives { get; init; }
    [JsonPropertyName("instrument_id")] public required long InstrumentId { get; init; }
    [JsonPropertyName("study_area_ids")] public required List<long> StudyAreaIds { get; init; }
}

