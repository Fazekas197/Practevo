using System;
using System.Collections.Generic;

namespace Backend.Modules.Identity.Features.Profiles.Entities;

public partial class Profile
{
    public Guid Id { get; set; }

    public bool Onboarded { get; set; }

    public string? LastName { get; set; }

    public string? FirstName { get; set; }

    public bool? Marketing { get; set; }

    public bool Gdpr { get; set; }

    public decimal? Disponibility { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Exercise> Exercises { get; set; } = new List<Exercise>();

    public virtual ICollection<Plan> Plans { get; set; } = new List<Plan>();

    public virtual ICollection<UserInstrument> UserInstruments { get; set; } = new List<UserInstrument>();
}
