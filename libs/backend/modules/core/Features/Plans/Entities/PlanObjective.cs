using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.Plans.Entities;

public partial class PlanObjective
{
    public long Id { get; set; }

    public long PlanId { get; set; }

    public string Objective { get; set; } = null!;

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Plan Plan { get; set; } = null!;
}
