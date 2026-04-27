using System;
using System.Collections.Generic;

namespace Backend.Modules.Core.Exercises.Entities;

public partial class Instrument
{
    public long Id { get; set; }

    public string Name { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();

    public virtual ICollection<UserInstrument> UserInstruments { get; set; } = new List<UserInstrument>();
}
