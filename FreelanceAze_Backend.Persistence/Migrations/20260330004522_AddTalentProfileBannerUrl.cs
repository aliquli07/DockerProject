using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelanceAze_Backend.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTalentProfileBannerUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BannerUrl",
                table: "TalentProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerUrl",
                table: "TalentProfiles");
        }
    }
}
