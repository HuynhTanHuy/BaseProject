using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_InventorySchedules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_InventorySchedules_InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.CreateTable(
                name: "InventoryScheduleStaffs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryScheduleStaffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                        column: x => x.InventoryScheduleId,
                        principalTable: "InventorySchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryScheduleStaffs_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryScheduleStaffs_InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                column: "InventoryScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryScheduleStaffs_StaffId",
                table: "InventoryScheduleStaffs",
                column: "StaffId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InventoryScheduleStaffs");

            migrationBuilder.AddColumn<Guid>(
                name: "InventoryScheduleId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_InventoryScheduleId",
                table: "Staffs",
                column: "InventoryScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_InventorySchedules_InventoryScheduleId",
                table: "Staffs",
                column: "InventoryScheduleId",
                principalTable: "InventorySchedules",
                principalColumn: "Id");
        }
    }
}
