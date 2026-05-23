namespace Backend.Modules.Analytics.Features.PlanAnalytics.Entities;

public class PlanAnalytics
{
    public long PlanId { get; set; }

    public decimal TotalPracticeTime { get; set; }

    public int SessionCount { get; set; }

    public int ObjectivesCompleted { get; set; }

    public int ObjectivesTotal { get; set; }

    public Dictionary<string, decimal> TimeByStudyArea { get; set; } = new();

    public Dictionary<string, decimal> TimeByJournalType { get; set; } = new();

    public Dictionary<string, int> SessionsByWeek { get; set; } = new();

    public DateTime ComputedAt { get; set; }
}
