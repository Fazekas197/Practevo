using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.StudyPlans.Entities;

public partial class JournalExercise
{
    public long Id { get; set; }

    public long JournalId { get; set; }

    public long? ExerciseId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal StudyTime { get; set; }

    public decimal Bpm { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Exercise? Exercise { get; set; }

    public virtual Journal Journal { get; set; } = null!;
}
