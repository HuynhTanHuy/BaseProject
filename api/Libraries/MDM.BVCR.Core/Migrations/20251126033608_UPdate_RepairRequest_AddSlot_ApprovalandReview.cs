using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class UPdate_RepairRequest_AddSlot_ApprovalandReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Review1",
                table: "RepairRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Review1ApprovalDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Review1ApproverId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Review2",
                table: "RepairRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Review2ApprovalDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Review2ApproverId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Survey1Content",
                table: "RepairRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Survey1Date",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Survey1EngineerId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Survey2Content",
                table: "RepairRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "Survey2Date",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Survey2EngineerId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_Review1ApproverId",
                table: "RepairRequests",
                column: "Review1ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_Review2ApproverId",
                table: "RepairRequests",
                column: "Review2ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_Survey1EngineerId",
                table: "RepairRequests",
                column: "Survey1EngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_Survey2EngineerId",
                table: "RepairRequests",
                column: "Survey2EngineerId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_Review1ApproverId",
                table: "RepairRequests",
                column: "Review1ApproverId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_Review2ApproverId",
                table: "RepairRequests",
                column: "Review2ApproverId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_Survey1EngineerId",
                table: "RepairRequests",
                column: "Survey1EngineerId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_Survey2EngineerId",
                table: "RepairRequests",
                column: "Survey2EngineerId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_Review1ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_Review2ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_Survey1EngineerId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_Survey2EngineerId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_Review1ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_Review2ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_Survey1EngineerId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_Survey2EngineerId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review1",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review1ApprovalDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review1ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review2",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review2ApprovalDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review2ApproverId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey1Content",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey1Date",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey1EngineerId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey2Content",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey2Date",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Survey2EngineerId",
                table: "RepairRequests");
        }
    }
}
