using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRegistry.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixTypoInPersonPersonalNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonalNummber",
                table: "People",
                newName: "PersonalNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonalNumber",
                table: "People",
                newName: "PersonalNummber");
        }
    }
}
