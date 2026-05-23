using System.Text.Json.Serialization;

namespace Backend.Modules.Analytics.Features.PlanAnalytics.DTOs;

public sealed record PlanAnalyticsResponseDto
{
    [JsonPropertyName("plan_id")] public required long PlanId { get; init; }
    [JsonPropertyName("total_practice_time")] public required decimal TotalPracticeTime { get; init; }
    [JsonPropertyName("session_count")] public required int SessionCount { get; init; }
    [JsonPropertyName("average_session_duration")] public required decimal AverageSessionDuration { get; init; }
    [JsonPropertyName("objectives_completed")] public required int ObjectivesCompleted { get; init; }
    [JsonPropertyName("objectives_total")] public required int ObjectivesTotal { get; init; }
    [JsonPropertyName("time_by_study_area")] public required Dictionary<string, decimal> TimeByStudyArea { get; init; }
    [JsonPropertyName("time_by_journal_type")] public required Dictionary<string, decimal> TimeByJournalType { get; init; }
    [JsonPropertyName("sessions_by_week")] public required Dictionary<string, int> SessionsByWeek { get; init; }
}
