using Backend.Modules.AiAssistant.Features.Assistant.Entities;
using Backend.Modules.AiAssistant.Features.Assistant.Services;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;

namespace Backend.Modules.AiAssistant.Infrastructure.Data;

public class AiAssistantDbContext(DbContextOptions<AiAssistantDbContext> options) : DbContext(options)
{
    public virtual DbSet<ChatSession> ChatSessions { get; set; }
    public virtual DbSet<ChatMessage> ChatMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Enforce the public schema for Supabase
        modelBuilder
            .HasPostgresEnum<AgentType>("agent_type", nameTranslator: new NpgsqlNullNameTranslator())
            .HasDefaultSchema("public");

        modelBuilder.Entity<ChatSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("chat_sessions_pkey");
            entity.ToTable("chat_sessions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Title).HasColumnName("title").HasMaxLength(255);
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("chat_messages_pkey");
            entity.ToTable("chat_messages");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.SessionId).HasColumnName("session_id");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Role).HasColumnName("role");
            entity.Property(e => e.AgentType)
                .HasColumnName("agent_type")
                .HasColumnType("agent_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("now()")
                .HasColumnName("created_at");

            entity.HasOne(d => d.Session)
                .WithMany(p => p.Messages)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("chat_messages_session_id_fkey");
        });
    }
}