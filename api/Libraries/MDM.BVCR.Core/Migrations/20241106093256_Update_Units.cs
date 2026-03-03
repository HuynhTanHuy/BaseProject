using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Units : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSentLowLevelWarning",
                table: "WarrantyUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentMediumLevelWarning",
                table: "WarrantyUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SentEmergencyLevelCount",
                table: "WarrantyUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentLowLevelWarning",
                table: "RepairUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentMediumLevelWarning",
                table: "RepairUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SentEmergencyLevelCount",
                table: "RepairUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentLowLevelWarning",
                table: "MaintenanceUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentMediumLevelWarning",
                table: "MaintenanceUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SentEmergencyLevelCount",
                table: "MaintenanceUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentLowLevelWarning",
                table: "LendingUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentMediumLevelWarning",
                table: "LendingUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SentEmergencyLevelCount",
                table: "LendingUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentLowLevelWarning",
                table: "InspectionUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentMediumLevelWarning",
                table: "InspectionUnits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SentEmergencyLevelCount",
                table: "InspectionUnits",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSentLowLevelWarning",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "IsSentMediumLevelWarning",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "SentEmergencyLevelCount",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "IsSentLowLevelWarning",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "IsSentMediumLevelWarning",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "SentEmergencyLevelCount",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "IsSentLowLevelWarning",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "IsSentMediumLevelWarning",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "SentEmergencyLevelCount",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "IsSentLowLevelWarning",
                table: "LendingUnits");

            migrationBuilder.DropColumn(
                name: "IsSentMediumLevelWarning",
                table: "LendingUnits");

            migrationBuilder.DropColumn(
                name: "SentEmergencyLevelCount",
                table: "LendingUnits");

            migrationBuilder.DropColumn(
                name: "IsSentLowLevelWarning",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "IsSentMediumLevelWarning",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "SentEmergencyLevelCount",
                table: "InspectionUnits");
        }
    }
}
