using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_RepairPlannings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_RepairRequests_RepairRequestId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "MaterialsRequiredForPurchase",
                table: "RepairRequests");

            migrationBuilder.RenameColumn(
                name: "RepairRequestId",
                table: "PlanningMaterials",
                newName: "RepairPlanningId");

            migrationBuilder.RenameIndex(
                name: "IX_PlanningMaterials_RepairRequestId",
                table: "PlanningMaterials",
                newName: "IX_PlanningMaterials_RepairPlanningId");

            migrationBuilder.AddColumn<Guid>(
                name: "EquipmentMovingId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExternalUnitAppointmentDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReviewApprovalDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ReviewApproverId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EquipmentMovings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RepairRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppointmentToMoveOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MovingOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppointmentToMoveInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MovingInDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveredEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeliveredDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReceivedEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReceivedDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeliveredUnitStaff = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceivedUnitStaff = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentMovings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_Departments_DeliveredDepartmentId",
                        column: x => x.DeliveredDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_Departments_ReceivedDepartmentId",
                        column: x => x.ReceivedDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_Staffs_DeliveredEngineerId",
                        column: x => x.DeliveredEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentMovings_Staffs_ReceivedEngineerId",
                        column: x => x.ReceivedEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "RepairPlannings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RepairRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApproverId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaterialsRequiredForPurchase = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PurchaseProfileCreated = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RejectReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Solution = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairPlannings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepairPlannings_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairPlannings_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RepairPlannings_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RepairPlannings_RepairRequests_RepairRequestId",
                        column: x => x.RepairRequestId,
                        principalTable: "RepairRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairPlannings_Staffs_ApproverId",
                        column: x => x.ApproverId,
                        principalTable: "Staffs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_ReviewApproverId",
                table: "RepairRequests",
                column: "ReviewApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_CreatorId",
                table: "EquipmentMovings",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_DeletorId",
                table: "EquipmentMovings",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_DeliveredDepartmentId",
                table: "EquipmentMovings",
                column: "DeliveredDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_DeliveredEngineerId",
                table: "EquipmentMovings",
                column: "DeliveredEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_ReceivedDepartmentId",
                table: "EquipmentMovings",
                column: "ReceivedDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_ReceivedEngineerId",
                table: "EquipmentMovings",
                column: "ReceivedEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentMovings_UpdatorId",
                table: "EquipmentMovings",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairPlannings_ApproverId",
                table: "RepairPlannings",
                column: "ApproverId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairPlannings_CreatorId",
                table: "RepairPlannings",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairPlannings_DeletorId",
                table: "RepairPlannings",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairPlannings_RepairRequestId",
                table: "RepairPlannings",
                column: "RepairRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairPlannings_UpdatorId",
                table: "RepairPlannings",
                column: "UpdatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_RepairPlannings_RepairPlanningId",
                table: "PlanningMaterials",
                column: "RepairPlanningId",
                principalTable: "RepairPlannings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Staffs_ReviewApproverId",
                table: "RepairRequests",
                column: "ReviewApproverId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanningMaterials_RepairPlannings_RepairPlanningId",
                table: "PlanningMaterials");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Staffs_ReviewApproverId",
                table: "RepairRequests");

            migrationBuilder.DropTable(
                name: "EquipmentMovings");

            migrationBuilder.DropTable(
                name: "RepairPlannings");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_ReviewApproverId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "EquipmentMovingId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "ExternalUnitAppointmentDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "ReviewApprovalDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "ReviewApproverId",
                table: "RepairRequests");

            migrationBuilder.RenameColumn(
                name: "RepairPlanningId",
                table: "PlanningMaterials",
                newName: "RepairRequestId");

            migrationBuilder.RenameIndex(
                name: "IX_PlanningMaterials_RepairPlanningId",
                table: "PlanningMaterials",
                newName: "IX_PlanningMaterials_RepairRequestId");

            migrationBuilder.AddColumn<string>(
                name: "MaterialsRequiredForPurchase",
                table: "RepairRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PlanningMaterials_RepairRequests_RepairRequestId",
                table: "PlanningMaterials",
                column: "RepairRequestId",
                principalTable: "RepairRequests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
