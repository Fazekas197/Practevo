using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.Core.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemovePlanObjectiveUniqueConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE plan_objectives DROP CONSTRAINT plan_objectives_plan_id_key;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE plan_objectives ADD CONSTRAINT plan_objectives_plan_id_key UNIQUE (plan_id);");
        }
    }
}
