using Backend.Modules.Analytics.Features.PlanAnalytics.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Infrastructure.Data;

public class AnalyticsDbContext(DbContextOptions<AnalyticsDbContext> options) : DbContext(options)
{
    public virtual DbSet<PlanAnalytics> PlanAnalytics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");

        modelBuilder.Entity<PlanAnalytics>(entity =>
        {
            entity.HasKey(e => e.PlanId).HasName("plan_analytics_pkey");
            entity.ToTable("plan_analytics");

            entity.Property(e => e.PlanId).ValueGeneratedNever().HasColumnName("plan_id");
            entity.Property(e => e.TotalPracticeTime).HasColumnName("total_practice_time");
            entity.Property(e => e.SessionCount).HasColumnName("session_count");
            entity.Property(e => e.ObjectivesCompleted).HasColumnName("objectives_completed");
            entity.Property(e => e.ObjectivesTotal).HasColumnName("objectives_total");
            entity.Property(e => e.TimeByStudyArea).HasColumnType("jsonb").HasColumnName("time_by_study_area");
            entity.Property(e => e.TimeByJournalType).HasColumnType("jsonb").HasColumnName("time_by_journal_type");
            entity.Property(e => e.SessionsByWeek).HasColumnType("jsonb").HasColumnName("sessions_by_week");
            entity.Property(e => e.ComputedAt).HasColumnName("computed_at");
        });
    }
}
