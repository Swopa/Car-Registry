using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRegistry.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Technical_TechnicalId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Technical_CarTypes_CarTypeId",
                table: "Technical");

            migrationBuilder.DropForeignKey(
                name: "FK_Technical_Colors_ColorId",
                table: "Technical");

            migrationBuilder.DropForeignKey(
                name: "FK_Technical_DrivingWheelSide_SteeringWheelSideId",
                table: "Technical");

            migrationBuilder.DropForeignKey(
                name: "FK_Technical_FuelTypes_FuelTypeId",
                table: "Technical");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Technical",
                table: "Technical");

            migrationBuilder.RenameTable(
                name: "Technical",
                newName: "TechnicalInfo");

            migrationBuilder.RenameColumn(
                name: "TechnicalId",
                table: "Operations",
                newName: "SteeringWheelSideId");

            migrationBuilder.RenameIndex(
                name: "IX_Operations_TechnicalId",
                table: "Operations",
                newName: "IX_Operations_SteeringWheelSideId");

            migrationBuilder.RenameIndex(
                name: "IX_Technical_SteeringWheelSideId",
                table: "TechnicalInfo",
                newName: "IX_TechnicalInfo_SteeringWheelSideId");

            migrationBuilder.RenameIndex(
                name: "IX_Technical_FuelTypeId",
                table: "TechnicalInfo",
                newName: "IX_TechnicalInfo_FuelTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Technical_ColorId",
                table: "TechnicalInfo",
                newName: "IX_TechnicalInfo_ColorId");

            migrationBuilder.RenameIndex(
                name: "IX_Technical_CarTypeId",
                table: "TechnicalInfo",
                newName: "IX_TechnicalInfo_CarTypeId");

            migrationBuilder.AddColumn<int>(
                name: "CarTypeId",
                table: "Operations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ColorId",
                table: "Operations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "FuelTypeId",
                table: "Operations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MarkId",
                table: "Operations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ModelId",
                table: "Operations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_TechnicalInfo",
                table: "TechnicalInfo",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_CarTypeId",
                table: "Operations",
                column: "CarTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_ColorId",
                table: "Operations",
                column: "ColorId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_FuelTypeId",
                table: "Operations",
                column: "FuelTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_MarkId",
                table: "Operations",
                column: "MarkId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_ModelId",
                table: "Operations",
                column: "ModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_CarTypes_CarTypeId",
                table: "Operations",
                column: "CarTypeId",
                principalTable: "CarTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Colors_ColorId",
                table: "Operations",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_DrivingWheelSide_SteeringWheelSideId",
                table: "Operations",
                column: "SteeringWheelSideId",
                principalTable: "DrivingWheelSide",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_FuelTypes_FuelTypeId",
                table: "Operations",
                column: "FuelTypeId",
                principalTable: "FuelTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Marks_MarkId",
                table: "Operations",
                column: "MarkId",
                principalTable: "Marks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Models_ModelId",
                table: "Operations",
                column: "ModelId",
                principalTable: "Models",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalInfo_CarTypes_CarTypeId",
                table: "TechnicalInfo",
                column: "CarTypeId",
                principalTable: "CarTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalInfo_Colors_ColorId",
                table: "TechnicalInfo",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalInfo_DrivingWheelSide_SteeringWheelSideId",
                table: "TechnicalInfo",
                column: "SteeringWheelSideId",
                principalTable: "DrivingWheelSide",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalInfo_FuelTypes_FuelTypeId",
                table: "TechnicalInfo",
                column: "FuelTypeId",
                principalTable: "FuelTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_CarTypes_CarTypeId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Colors_ColorId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_DrivingWheelSide_SteeringWheelSideId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_FuelTypes_FuelTypeId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Marks_MarkId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Models_ModelId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalInfo_CarTypes_CarTypeId",
                table: "TechnicalInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalInfo_Colors_ColorId",
                table: "TechnicalInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalInfo_DrivingWheelSide_SteeringWheelSideId",
                table: "TechnicalInfo");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalInfo_FuelTypes_FuelTypeId",
                table: "TechnicalInfo");

            migrationBuilder.DropIndex(
                name: "IX_Operations_CarTypeId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_ColorId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_FuelTypeId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_MarkId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_ModelId",
                table: "Operations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TechnicalInfo",
                table: "TechnicalInfo");

            migrationBuilder.DropColumn(
                name: "CarTypeId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "ColorId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "FuelTypeId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "MarkId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "ModelId",
                table: "Operations");

            migrationBuilder.RenameTable(
                name: "TechnicalInfo",
                newName: "Technical");

            migrationBuilder.RenameColumn(
                name: "SteeringWheelSideId",
                table: "Operations",
                newName: "TechnicalId");

            migrationBuilder.RenameIndex(
                name: "IX_Operations_SteeringWheelSideId",
                table: "Operations",
                newName: "IX_Operations_TechnicalId");

            migrationBuilder.RenameIndex(
                name: "IX_TechnicalInfo_SteeringWheelSideId",
                table: "Technical",
                newName: "IX_Technical_SteeringWheelSideId");

            migrationBuilder.RenameIndex(
                name: "IX_TechnicalInfo_FuelTypeId",
                table: "Technical",
                newName: "IX_Technical_FuelTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_TechnicalInfo_ColorId",
                table: "Technical",
                newName: "IX_Technical_ColorId");

            migrationBuilder.RenameIndex(
                name: "IX_TechnicalInfo_CarTypeId",
                table: "Technical",
                newName: "IX_Technical_CarTypeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Technical",
                table: "Technical",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Technical_TechnicalId",
                table: "Operations",
                column: "TechnicalId",
                principalTable: "Technical",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technical_CarTypes_CarTypeId",
                table: "Technical",
                column: "CarTypeId",
                principalTable: "CarTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technical_Colors_ColorId",
                table: "Technical",
                column: "ColorId",
                principalTable: "Colors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technical_DrivingWheelSide_SteeringWheelSideId",
                table: "Technical",
                column: "SteeringWheelSideId",
                principalTable: "DrivingWheelSide",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Technical_FuelTypes_FuelTypeId",
                table: "Technical",
                column: "FuelTypeId",
                principalTable: "FuelTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
