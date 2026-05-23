using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.Analytics.Migrations
{
    /// <inheritdoc />
    public partial class InitialAnalyticsSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.CreateTable(
                name: "plan_analytics",
                schema: "public",
                columns: table => new
                {
                    plan_id = table.Column<long>(type: "bigint", nullable: false),
                    total_practice_time = table.Column<decimal>(type: "numeric", nullable: false),
                    session_count = table.Column<int>(type: "integer", nullable: false),
                    objectives_completed = table.Column<int>(type: "integer", nullable: false),
                    objectives_total = table.Column<int>(type: "integer", nullable: false),
                    time_by_study_area = table.Column<Dictionary<string, decimal>>(type: "jsonb", nullable: false),
                    time_by_journal_type = table.Column<Dictionary<string, decimal>>(type: "jsonb", nullable: false),
                    sessions_by_week = table.Column<Dictionary<string, int>>(type: "jsonb", nullable: false),
                    computed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("plan_analytics_pkey", x => x.plan_id);
                });

            migrationBuilder.Sql(@"
                ALTER TABLE public.plan_analytics
                ADD CONSTRAINT fk_plan_analytics_plan_id
                FOREIGN KEY (plan_id) REFERENCES public.plans (id) ON DELETE CASCADE;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "plan_analytics",
                schema: "public");
        }
    }
}
