using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Core._Staging;

public partial class PostgresContext : DbContext
{
    public PostgresContext()
    {
    }

    public PostgresContext(DbContextOptions<PostgresContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Exercise> Exercises { get; set; }

    public virtual DbSet<ExerciseTip> ExerciseTips { get; set; }

    public virtual DbSet<Instrument> Instruments { get; set; }

    public virtual DbSet<Journal> Journals { get; set; }

    public virtual DbSet<JournalExercise> JournalExercises { get; set; }

    public virtual DbSet<Plan> Plans { get; set; }

    public virtual DbSet<PlanArea> PlanAreas { get; set; }

    public virtual DbSet<PlanObjective> PlanObjectives { get; set; }

    public virtual DbSet<Profile> Profiles { get; set; }

    public virtual DbSet<StudyArea> StudyAreas { get; set; }

    public virtual DbSet<UserInstrument> UserInstruments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("Journal Type", new[] { "Core Concepts", "Application", "Creativity" })
            .HasPostgresEnum("auth", "aal_level", new[] { "aal1", "aal2", "aal3" })
            .HasPostgresEnum("auth", "code_challenge_method", new[] { "s256", "plain" })
            .HasPostgresEnum("auth", "factor_status", new[] { "unverified", "verified" })
            .HasPostgresEnum("auth", "factor_type", new[] { "totp", "webauthn", "phone" })
            .HasPostgresEnum("auth", "oauth_authorization_status", new[] { "pending", "approved", "denied", "expired" })
            .HasPostgresEnum("auth", "oauth_client_type", new[] { "public", "confidential" })
            .HasPostgresEnum("auth", "oauth_registration_type", new[] { "dynamic", "manual" })
            .HasPostgresEnum("auth", "oauth_response_type", new[] { "code" })
            .HasPostgresEnum("auth", "one_time_token_type", new[] { "confirmation_token", "reauthentication_token", "recovery_token", "email_change_token_new", "email_change_token_current", "phone_change_token" })
            .HasPostgresEnum("realtime", "action", new[] { "INSERT", "UPDATE", "DELETE", "TRUNCATE", "ERROR" })
            .HasPostgresEnum("realtime", "equality_op", new[] { "eq", "neq", "lt", "lte", "gt", "gte", "in" })
            .HasPostgresEnum("storage", "buckettype", new[] { "STANDARD", "ANALYTICS", "VECTOR" })
            .HasPostgresExtension("extensions", "pg_stat_statements")
            .HasPostgresExtension("extensions", "pgcrypto")
            .HasPostgresExtension("extensions", "uuid-ossp")
            .HasPostgresExtension("vault", "supabase_vault");

        modelBuilder.Entity<Exercise>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exercises_pkey");

            entity.ToTable("exercises");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AiGenerated).HasColumnName("ai_generated");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Steps)
                .HasColumnType("jsonb")
                .HasColumnName("steps");
            entity.Property(e => e.StudyAreaId).HasColumnName("study_area_id");
            entity.Property(e => e.UserId)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("user_id");

            entity.HasOne(d => d.StudyArea).WithMany(p => p.Exercises)
                .HasForeignKey(d => d.StudyAreaId)
                .HasConstraintName("exercises_study_area_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Exercises)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("exercises_user_id_fkey");
        });

        modelBuilder.Entity<ExerciseTip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exercise_tips_pkey");

            entity.ToTable("exercise_tips");

            entity.HasIndex(e => new { e.ExerciseId, e.OrderNr }, "unique_tip_order").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.ExerciseId).HasColumnName("exercise_id");
            entity.Property(e => e.OrderNr).HasColumnName("order_nr");

            entity.HasOne(d => d.Exercise).WithMany(p => p.ExerciseTips)
                .HasForeignKey(d => d.ExerciseId)
                .HasConstraintName("exercise_tips_exercise_id_fkey");
        });

        modelBuilder.Entity<Instrument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("instruments_pkey");

            entity.ToTable("instruments");

            entity.HasIndex(e => e.Name, "instruments_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Journal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("journal_pkey");

            entity.ToTable("journals");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.TotalTime).HasColumnName("total_time");

            entity.HasOne(d => d.Plan).WithMany(p => p.Journals)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("journal_plan_id_fkey");
        });

        modelBuilder.Entity<JournalExercise>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("journal_exercises_pkey");

            entity.ToTable("journal_exercises");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bpm)
                .HasDefaultValueSql("'120'::numeric")
                .HasColumnName("bpm");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ExerciseId).HasColumnName("exercise_id");
            entity.Property(e => e.JournalId).HasColumnName("journal_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.StudyTime)
                .HasDefaultValueSql("'1'::numeric")
                .HasColumnName("study_time");

            entity.HasOne(d => d.Exercise).WithMany(p => p.JournalExercises)
                .HasForeignKey(d => d.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("journal_exercises_exercise_id_fkey");

            entity.HasOne(d => d.Journal).WithMany(p => p.JournalExercises)
                .HasForeignKey(d => d.JournalId)
                .HasConstraintName("journal_exercises_journal_id_fkey");
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("study_plan_pkey");

            entity.ToTable("plans");

            entity.HasIndex(e => new { e.UserId, e.InstrumentId }, "unique_instrument_plan").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.FinishDate).HasColumnName("finish_date");
            entity.Property(e => e.InstrumentId).HasColumnName("instrument_id");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false)
                .HasColumnName("isCompleted");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.UserId)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("user_id");

            entity.HasOne(d => d.Instrument).WithMany(p => p.Plans)
                .HasForeignKey(d => d.InstrumentId)
                .HasConstraintName("study_plan_instrument_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Plans)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("study_plan_user_id_fkey");
        });

        modelBuilder.Entity<PlanArea>(entity =>
        {
            entity.HasKey(e => new { e.PlanId, e.StudyAreaId }).HasName("plan_areas_pkey");

            entity.ToTable("plan_areas");

            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.StudyAreaId).HasColumnName("study_area_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Plan).WithMany(p => p.PlanAreas)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("plan_areas_plan_id_fkey");

            entity.HasOne(d => d.StudyArea).WithMany(p => p.PlanAreas)
                .HasForeignKey(d => d.StudyAreaId)
                .HasConstraintName("plan_areas_study_area_id_fkey");
        });

        modelBuilder.Entity<PlanObjective>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("plan_objectives_pkey");

            entity.ToTable("plan_objectives");

            entity.HasIndex(e => e.PlanId, "plan_objectives_plan_id_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.IsCompleted)
                .HasDefaultValue(false)
                .HasColumnName("isCompleted");
            entity.Property(e => e.Objective).HasColumnName("objective");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");

            entity.HasOne(d => d.Plan).WithOne(p => p.PlanObjective)
                .HasForeignKey<PlanObjective>(d => d.PlanId)
                .HasConstraintName("plan_objectives_plan_id_fkey");
        });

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

        modelBuilder.Entity<StudyArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("study_areas_pkey");

            entity.ToTable("study_areas");

            entity.HasIndex(e => e.Name, "study_areas_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<UserInstrument>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.InstrumentId }).HasName("user_instruments_pkey");

            entity.ToTable("user_instruments");

            entity.Property(e => e.UserId)
                .HasDefaultValueSql("gen_random_uuid()")
                .HasColumnName("user_id");
            entity.Property(e => e.InstrumentId).HasColumnName("instrument_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Instrument).WithMany(p => p.UserInstruments)
                .HasForeignKey(d => d.InstrumentId)
                .HasConstraintName("user_instruments_instrument_id_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.UserInstruments)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("user_instruments_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
