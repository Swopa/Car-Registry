using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRegistry.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOperationsToPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PersonId1",
                table: "Operations",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Operations_PersonId1",
                table: "Operations",
                column: "PersonId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_People_PersonId1",
                table: "Operations",
                column: "PersonId1",
                principalTable: "People",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_People_PersonId1",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_PersonId1",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "PersonId1",
                table: "Operations");
        }
    }
}
