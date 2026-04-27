using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Features.Plans.Entities;

public partial class PlanArea
{
    public long PlanId { get; set; }

    public long StudyAreaId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Plan Plan { get; set; } = null!;

    public virtual StudyArea StudyArea { get; set; } = null!;
}
