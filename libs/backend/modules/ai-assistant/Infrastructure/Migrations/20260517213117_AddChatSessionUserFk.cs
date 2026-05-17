using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Modules.AiAssistant.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChatSessionUserFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE public.chat_sessions
                ADD CONSTRAINT fk_chat_sessions_user_id
                FOREIGN KEY (user_id) REFERENCES public.profiles (id) ON DELETE CASCADE;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                ALTER TABLE public.chat_sessions
                DROP CONSTRAINT fk_chat_sessions_user_id;
            ");
        }
    }
}
