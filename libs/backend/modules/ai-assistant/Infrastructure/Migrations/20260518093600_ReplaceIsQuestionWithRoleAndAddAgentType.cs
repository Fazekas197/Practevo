using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.AiAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceIsQuestionWithRoleAndAddAgentType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:agent_type", "Teacher,ExerciseGenerator");

            migrationBuilder.Sql("CREATE TYPE IF NOT EXISTS agent_type AS ENUM ('Teacher', 'ExerciseGenerator');");

            migrationBuilder.DropColumn(
                name: "is_question",
                table: "chat_messages");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "chat_messages",
                type: "text",
                nullable: false,
                defaultValue: "user");

            migrationBuilder.AddColumn<string>(
                name: "agent_type",
                table: "chat_messages",
                type: "agent_type",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "role",
                table: "chat_messages");

            migrationBuilder.DropColumn(
                name: "agent_type",
                table: "chat_messages");

            migrationBuilder.AddColumn<bool>(
                name: "is_question",
                table: "chat_messages",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:Enum:agent_type", "Teacher,ExerciseGenerator");
        }
    }
}
