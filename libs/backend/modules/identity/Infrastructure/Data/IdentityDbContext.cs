using Microsoft.EntityFrameworkCore;
using Backend.Modules.Identity.Features.Profiles.Entities;

namespace Backend.Modules.Identity.Infrastructure.Data;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Profile> Profiles { get; set; }
    public virtual DbSet<UserInstrument> UserInstruments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enforce the public schema for Supabase
        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<Profile>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("profiles_pkey");
            entity.ToTable("profiles");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Disponibility)
                .HasDefaultValueSql("'1'::numeric")
                .HasColumnName("disponibility");
            entity.Property(e => e.FirstName).HasColumnName("first_name");
            entity.Property(e => e.Gdpr)
                .HasDefaultValue(false)
                .HasColumnName("gdpr");
            entity.Property(e => e.LastName).HasColumnName("last_name");
            entity.Property(e => e.Marketing).HasColumnName("marketing");
            entity.Property(e => e.Onboarded)
                .HasDefaultValue(false)
                .HasColumnName("onboarded");
        });

        modelBuilder.Entity<UserInstrument>(entity =>
        {
            // Composite Key mapped exactly as Supabase expects
            entity.HasKey(e => new { e.UserId, e.InstrumentId }).HasName("user_instruments_pkey");
            entity.ToTable("user_instruments");

            entity.Property(e => e.UserId)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("user_id");
            entity.Property(e => e.InstrumentId).HasColumnName("instrument_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            // Mapping to the Profile table
            entity.HasOne(d => d.User).WithMany(p => p.UserInstruments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_instruments_user_id_fkey");
        });
    }
}