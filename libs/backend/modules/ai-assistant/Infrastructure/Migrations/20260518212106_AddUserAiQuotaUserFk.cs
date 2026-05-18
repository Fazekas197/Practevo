using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.AiAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserAiQuotaUserFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE public.user_ai_quota
                ADD CONSTRAINT fk_user_ai_quota_user_id
                FOREIGN KEY (user_id) REFERENCES public.profiles (id) ON DELETE CASCADE;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE public.user_ai_quota
                DROP CONSTRAINT fk_user_ai_quota_user_id;
            ");
        }
    }
}
