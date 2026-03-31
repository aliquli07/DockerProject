using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreelanceAze_Backend.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class freelancee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // This migration was generated after verification, audit, chat and
            // workspace schema pieces had already been applied through earlier
            // migrations and bootstrap SQL. Replaying those operations causes
            // duplicate-column / duplicate-table startup failures on existing
            // databases, so it is intentionally left empty.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
