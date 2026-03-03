using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePlanningMaterialRepairRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AssignerId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlanningQuantity",
                table: "PlanningMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_AssignerId",
                table: "RepairRequests",
                column: "AssignerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_AssignerId",
                table: "RepairRequests",
                column: "AssignerId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_AssignerId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_AssignerId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "AssignerId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "PlanningQuantity",
                table: "PlanningMaterials");
        }
    }
}
