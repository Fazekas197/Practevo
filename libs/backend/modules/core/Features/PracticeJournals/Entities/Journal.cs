using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.StudyPlans.Entities;

public partial class Journal
{
    public long Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public long PlanId { get; set; }

    public decimal TotalTime { get; set; }

    public virtual ICollection<JournalExercise> JournalExercises { get; set; } = new List<JournalExercise>();

    public virtual Plan Plan { get; set; } = null!;
}
