using System;
using System.Collections.Generic;

namespace Backend.Modules.Core._Staging;

public partial class Plan
{
    public long Id { get; set; }

    public Guid UserId { get; set; }

    public long InstrumentId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public DateTime? FinishDate { get; set; }

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Instrument Instrument { get; set; } = null!;

    public virtual ICollection<Journal> Journals { get; set; } = new List<Journal>();

    public virtual ICollection<PlanArea> PlanAreas { get; set; } = new List<PlanArea>();

    public virtual PlanObjective? PlanObjective { get; set; }

    public virtual Profile User { get; set; } = null!;
}
