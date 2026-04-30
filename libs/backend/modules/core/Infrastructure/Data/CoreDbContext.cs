using Microsoft.EntityFrameworkCore;
using Backend.Modules.Core.Features.Journals.Entities;

namespace Backend.Modules.Core.Infrastructure.Data;

public class CoreDbContext(DbContextOptions<CoreDbContext> options) : DbContext(options)
{
    public virtual DbSet<Exercise> Exercises { get; set; }
    public virtual DbSet<ExerciseTip> ExerciseTips { get; set; }
    public virtual DbSet<Instrument> Instruments { get; set; }
    public virtual DbSet<Journal> Journals { get; set; }
    public virtual DbSet<JournalExercise> JournalExercises { get; set; }
    public virtual DbSet<Plan> Plans { get; set; }
    public virtual DbSet<PlanArea> PlanAreas { get; set; }
    public virtual DbSet<PlanObjective> PlanObjectives { get; set; }
    public virtual DbSet<StudyArea> StudyAreas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Kept necessary Postgres extensions for Supabase UUIDs
        modelBuilder
            .HasPostgresEnum<JournalType>("Journal Type")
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
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Steps).HasColumnType("jsonb").HasColumnName("steps");
            entity.Property(e => e.StudyAreaId).HasColumnName("study_area_id");
            entity.Property(e => e.UserId).HasDefaultValueSql("gen_random_uuid()").HasColumnName("user_id");

            entity.HasOne(d => d.StudyArea).WithMany(p => p.Exercises)
                .HasForeignKey(d => d.StudyAreaId)
                .HasConstraintName("exercises_study_area_id_fkey");
        });

        modelBuilder.Entity<ExerciseTip>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("exercise_tips_pkey");
            entity.ToTable("exercise_tips");
            entity.HasIndex(e => new { e.ExerciseId, e.OrderNr }, "unique_tip_order").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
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
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<Journal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("journal_pkey");
            entity.ToTable("journals");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.TotalTime).HasColumnName("total_time");
            entity.Property(e => e.Type)
                .HasColumnName("type")
                .HasColumnType("\"Journal Type\"");

            entity.HasOne(d => d.Plan).WithMany(p => p.Journals)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("journal_plan_id_fkey");
        });

        modelBuilder.Entity<JournalExercise>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("journal_exercises_pkey");
            entity.ToTable("journal_exercises");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Bpm).HasDefaultValueSql("'120'::numeric").HasColumnName("bpm");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.ExerciseId).HasColumnName("exercise_id");
            entity.Property(e => e.JournalId).HasColumnName("journal_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.StudyTime).HasDefaultValueSql("'1'::numeric").HasColumnName("study_time");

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
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.FinishDate).HasColumnName("finish_date");
            entity.Property(e => e.InstrumentId).HasColumnName("instrument_id");
            entity.Property(e => e.IsCompleted).HasDefaultValue(false).HasColumnName("isCompleted");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.UserId).HasDefaultValueSql("gen_random_uuid()").HasColumnName("user_id");

            entity.HasOne(d => d.Instrument).WithMany(p => p.Plans)
                .HasForeignKey(d => d.InstrumentId)
                .HasConstraintName("study_plan_instrument_id_fkey");
        });

        modelBuilder.Entity<PlanArea>(entity =>
        {
            entity.HasKey(e => new { e.PlanId, e.StudyAreaId }).HasName("plan_areas_pkey");
            entity.ToTable("plan_areas");

            entity.Property(e => e.PlanId).HasColumnName("plan_id");
            entity.Property(e => e.StudyAreaId).HasColumnName("study_area_id");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");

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
            entity.HasIndex(e => e.PlanId, "plan_objectives_plan_id_key");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.IsCompleted).HasDefaultValue(false).HasColumnName("isCompleted");
            entity.Property(e => e.Objective).HasColumnName("objective");
            entity.Property(e => e.PlanId).HasColumnName("plan_id");

            entity.HasOne(d => d.Plan).WithMany(p => p.PlanObjectives)
                .HasForeignKey(d => d.PlanId)
                .HasConstraintName("plan_objectives_plan_id_fkey");
        });

        modelBuilder.Entity<StudyArea>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("study_areas_pkey");
            entity.ToTable("study_areas");
            entity.HasIndex(e => e.Name, "study_areas_name_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("now()").HasColumnName("created_at");
            entity.Property(e => e.Name).HasColumnName("name");
        });
    }
}