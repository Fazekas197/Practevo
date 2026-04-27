using System;
using System.Collections.Generic;

namespace Backend.Modules.Identity.Features.Profiles.Entities;

public partial class UserInstrument
{
    public Guid UserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public long InstrumentId { get; set; }

    public virtual Instrument Instrument { get; set; } = null!;

    public virtual Profile User { get; set; } = null!;
}
