using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.Exercises.Entities;

public partial class StudyArea
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();

    public virtual ICollection<PlanArea> PlanAreas { get; set; } = new List<PlanArea>();
}
