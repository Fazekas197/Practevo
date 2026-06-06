using System.Globalization;
using Backend.Modules.Analytics.Features.PlanAnalytics.Entities;
using Backend.Modules.Analytics.Infrastructure.Data;
using Backend.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Handlers;

public class PlanCompletedHandler(AnalyticsDbContext db) : INotificationHandler<PlanCompletedEvent>
{
    public async Task Handle(PlanCompletedEvent notification, CancellationToken cancellationToken)
    {
        // Build exercise ID → study area name lookup
        var studyAreaLookup = notification.ExerciseStudyAreas
            .ToDictionary(e => e.ExerciseId, e => e.StudyAreaName);

        // Build journal ID → journal type lookup for fallback
        var journalTypeLookup = notification.Journals
            .ToDictionary(j => j.Id, j => j.Type);

        // Time by Study Area: group journal exercises by study area and sum study time
        var timeByStudyArea = new Dictionary<string, decimal>();
        foreach (var je in notification.JournalExercises)
        {
            string areaName;
            if (je.ExerciseId.HasValue && studyAreaLookup.TryGetValue(je.ExerciseId.Value, out var name))
                areaName = name;
            else
                areaName = journalTypeLookup.TryGetValue(je.JournalId, out var journalType) ? journalType : "Other";

            if (timeByStudyArea.ContainsKey(areaName))
                timeByStudyArea[areaName] += je.StudyTime;
            else
                timeByStudyArea[areaName] = je.StudyTime;
        }

        // Time by Journal Type: group journals by type and sum total time
        var timeByJournalType = notification.Journals
            .GroupBy(j => j.Type)
            .ToDictionary(g => g.Key, g => g.Sum(j => j.TotalTime));

        // Sessions by Week: group journals by ISO week and sum time
        var sessionsByWeek = notification.Journals
            .GroupBy(j =>
            {
                var year = ISOWeek.GetYear(j.CreatedAt);
                var week = ISOWeek.GetWeekOfYear(j.CreatedAt);
                return $"{year}-W{week:D2}";
            })
            .ToDictionary(g => g.Key, g => (int)Math.Round(g.Sum(j => j.TotalTime)));

        // Scalar values
        var totalPracticeTime = notification.Journals.Sum(j => j.TotalTime);
        var sessionCount = notification.Journals.Count;

        // Upsert: replace if exists, insert if not
        var existing = await db.PlanAnalytics
            .FirstOrDefaultAsync(pa => pa.PlanId == notification.PlanId, cancellationToken);

        if (existing != null)
        {
            existing.TotalPracticeTime = totalPracticeTime;
            existing.SessionCount = sessionCount;
            existing.ObjectivesCompleted = notification.ObjectivesCompleted;
            existing.ObjectivesTotal = notification.ObjectivesTotal;
            existing.TimeByStudyArea = timeByStudyArea;
            existing.TimeByJournalType = timeByJournalType;
            existing.SessionsByWeek = sessionsByWeek;
            existing.ComputedAt = DateTime.UtcNow;
        }
        else
        {
            db.PlanAnalytics.Add(new PlanAnalytics
            {
                PlanId = notification.PlanId,
                TotalPracticeTime = totalPracticeTime,
                SessionCount = sessionCount,
                ObjectivesCompleted = notification.ObjectivesCompleted,
                ObjectivesTotal = notification.ObjectivesTotal,
                TimeByStudyArea = timeByStudyArea,
                TimeByJournalType = timeByJournalType,
                SessionsByWeek = sessionsByWeek,
                ComputedAt = DateTime.UtcNow,
            });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
