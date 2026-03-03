using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_EquipmentMovings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRemindMovingIn",
                table: "EquipmentMovings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRemindMovingOut",
                table: "EquipmentMovings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "RepairUnitId",
                table: "EquipmentMovings",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_RepairUnitId",
                table: "EquipmentMovings",
                column: "RepairUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentMovings_RepairUnits_RepairUnitId",
                table: "EquipmentMovings",
                column: "RepairUnitId",
                principalTable: "RepairUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentMovings_RepairUnits_RepairUnitId",
                table: "EquipmentMovings");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentMovings_RepairUnitId",
                table: "EquipmentMovings");

            migrationBuilder.DropColumn(
                name: "IsRemindMovingIn",
                table: "EquipmentMovings");

            migrationBuilder.DropColumn(
                name: "IsRemindMovingOut",
                table: "EquipmentMovings");

            migrationBuilder.DropColumn(
                name: "RepairUnitId",
                table: "EquipmentMovings");
        }
    }
}
