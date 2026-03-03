using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_ConsumableMaterials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpiryDate",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "FactoryExitDate",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "ManufacturingDate",
                table: "ConsumableMaterials");

            migrationBuilder.AddColumn<string>(
                name: "ManufacturingCountry",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ManufacturingCountry",
                table: "ConsumableMaterials");

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpiryDate",
                table: "ConsumableMaterials",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FactoryExitDate",
                table: "ConsumableMaterials",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ManufacturingDate",
                table: "ConsumableMaterials",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }
    }
}
