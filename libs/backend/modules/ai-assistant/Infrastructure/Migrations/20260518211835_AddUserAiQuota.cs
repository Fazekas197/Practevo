using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.AiAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAiQuota : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:agent_type", "ExerciseGenerator,Teacher")
                .Annotation("Npgsql:Enum:agent_type.AgentType", "Teacher,ExerciseGenerator")
                .OldAnnotation("Npgsql:Enum:agent_type", "Teacher,ExerciseGenerator");

            migrationBuilder.CreateTable(
                name: "user_ai_quota",
                schema: "public",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    messages_used = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    tokens_used = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    window_start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("user_ai_quota_pkey", x => x.user_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "user_ai_quota",
                schema: "public");

            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:agent_type", "Teacher,ExerciseGenerator")
                .OldAnnotation("Npgsql:Enum:agent_type", "ExerciseGenerator,Teacher")
                .OldAnnotation("Npgsql:Enum:agent_type.AgentType", "Teacher,ExerciseGenerator");
        }
    }
}
