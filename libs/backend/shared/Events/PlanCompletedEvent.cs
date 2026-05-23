namespace Backend.Shared.Events;

using MediatR;

public record JournalEntry(long Id, string Type, DateTime CreatedAt, decimal TotalTime);
public record JournalExerciseEntry(long JournalId, long? ExerciseId, decimal StudyTime);
public record ExerciseStudyAreaMapping(long ExerciseId, long StudyAreaId, string StudyAreaName);

public record PlanCompletedEvent(
    long PlanId,
    List<JournalEntry> Journals,
    List<JournalExerciseEntry> JournalExercises,
    List<ExerciseStudyAreaMapping> ExerciseStudyAreas,
    int ObjectivesCompleted,
    int ObjectivesTotal
) : INotification;
