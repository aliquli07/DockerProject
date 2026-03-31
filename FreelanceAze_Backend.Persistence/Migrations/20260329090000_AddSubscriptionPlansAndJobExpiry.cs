using FreelanceAze_Backend.Persistence.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelanceAze_Backend.Persistence.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260329090000_AddSubscriptionPlansAndJobExpiry")]
    public partial class AddSubscriptionPlansAndJobExpiry : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'[dbo].[AspNetUsers]', N'SubscriptionActivatedAt') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[AspNetUsers] ADD [SubscriptionActivatedAt] datetime2 NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'[dbo].[AspNetUsers]', N'SubscriptionPlan') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[AspNetUsers] ADD [SubscriptionPlan] int NOT NULL CONSTRAINT [DF_AspNetUsers_SubscriptionPlan] DEFAULT 0;
                END
                """);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'[dbo].[JobPosts]', N'ExpiresAt') IS NULL
                BEGIN
                    ALTER TABLE [dbo].[JobPosts] ADD [ExpiresAt] datetime2 NULL;
                END
                """);

            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_JobPosts_UserId_Status_Visibility' AND object_id = OBJECT_ID(N'[dbo].[JobPosts]'))
                BEGIN
                    DROP INDEX [IX_JobPosts_UserId_Status_Visibility] ON [dbo].[JobPosts];
                END
                """);

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_JobPosts_UserId_Status_Visibility_ExpiresAt' AND object_id = OBJECT_ID(N'[dbo].[JobPosts]'))
                BEGIN
                    CREATE INDEX [IX_JobPosts_UserId_Status_Visibility_ExpiresAt] ON [dbo].[JobPosts]([UserId], [Status], [Visibility], [ExpiresAt]);
                END
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_JobPosts_UserId_Status_Visibility_ExpiresAt' AND object_id = OBJECT_ID(N'[dbo].[JobPosts]'))
                BEGIN
                    DROP INDEX [IX_JobPosts_UserId_Status_Visibility_ExpiresAt] ON [dbo].[JobPosts];
                END
                """);

            migrationBuilder.DropColumn(
                name: "SubscriptionActivatedAt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SubscriptionPlan",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "ExpiresAt",
                table: "JobPosts");

            migrationBuilder.Sql(
                """
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_JobPosts_UserId_Status_Visibility' AND object_id = OBJECT_ID(N'[dbo].[JobPosts]'))
                BEGIN
                    CREATE INDEX [IX_JobPosts_UserId_Status_Visibility] ON [dbo].[JobPosts]([UserId], [Status], [Visibility]);
                END
                """);
        }
    }
}
