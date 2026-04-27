using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.Exercises.Entities;

public partial class ExerciseTip
{
    public long Id { get; set; }

    public long ExerciseId { get; set; }

    public long OrderNr { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Exercise Exercise { get; set; } = null!;
}
