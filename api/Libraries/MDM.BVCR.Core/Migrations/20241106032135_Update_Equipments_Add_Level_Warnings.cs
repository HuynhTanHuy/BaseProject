using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Equipments_Add_Level_Warnings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmergencyLevelWarningOnDate",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EmergencyLevelWarningOnUsage",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LowLevelWarningOnDate",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LowLevelWarningOnUsage",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MaintenanceCycleOnUsage",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MediumLevelWarningOnDate",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MediumLevelWarningOnUsage",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EmergencyLevelWarningOnDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "EmergencyLevelWarningOnUsage",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "LowLevelWarningOnDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "LowLevelWarningOnUsage",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "MaintenanceCycleOnUsage",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "MediumLevelWarningOnDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "MediumLevelWarningOnUsage",
                table: "Equipments");
        }
    }
}
