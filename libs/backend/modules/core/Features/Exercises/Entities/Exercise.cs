using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Exercises.Entities;

public partial class Exercise
{
    public long Id { get; set; }

    public Guid UserId { get; set; }

    public long StudyAreaId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Steps { get; set; } = null!;

    public bool? AiGenerated { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ExerciseTip> ExerciseTips { get; set; } = new List<ExerciseTip>();

    public virtual ICollection<JournalExercise> JournalExercises { get; set; } = new List<JournalExercise>();

    public virtual StudyArea StudyArea { get; set; } = null!;

    public virtual Profile User { get; set; } = null!;
}
