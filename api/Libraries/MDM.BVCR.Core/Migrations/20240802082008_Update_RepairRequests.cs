using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_RepairRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Storages_StorageId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Equipments_EquimentId",
                table: "RepairRequests");

            migrationBuilder.DropTable(
                name: "ScheduleEquipmentStatuses");

            migrationBuilder.DropTable(
                name: "ScheduleEquipments");

            migrationBuilder.DropTable(
                name: "ScheduleDepartments");

            migrationBuilder.RenameColumn(
                name: "EquimentId",
                table: "RepairRequests",
                newName: "EquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairRequests_EquimentId",
                table: "RepairRequests",
                newName: "IX_RepairRequests_EquipmentId");

            migrationBuilder.RenameColumn(
                name: "StorageId",
                table: "Equipments",
                newName: "PurchaseProposalFormId");

            migrationBuilder.RenameIndex(
                name: "IX_Equipments_StorageId",
                table: "Equipments",
                newName: "IX_Equipments_PurchaseProposalFormId");

            migrationBuilder.CreateTable(
                name: "InventoryDepartments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ExcuteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentApproveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryDepartments_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryDepartments_InventorySchedules_InventoryScheduleId",
                        column: x => x.InventoryScheduleId,
                        principalTable: "InventorySchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryDepartments_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryEquipments_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryEquipments_InventoryDepartments_InventoryDepartmentId",
                        column: x => x.InventoryDepartmentId,
                        principalTable: "InventoryDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryEquipmentStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InventoryEquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryEquipmentStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryEquipmentStatuses_InventoryEquipments_InventoryEquipmentId",
                        column: x => x.InventoryEquipmentId,
                        principalTable: "InventoryEquipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryEquipmentStatuses_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDepartments_DepartmentId",
                table: "InventoryDepartments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDepartments_InventoryScheduleId",
                table: "InventoryDepartments",
                column: "InventoryScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryDepartments_StaffId",
                table: "InventoryDepartments",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEquipments_EquipmentId",
                table: "InventoryEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEquipments_InventoryDepartmentId",
                table: "InventoryEquipments",
                column: "InventoryDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEquipmentStatuses_InventoryEquipmentId",
                table: "InventoryEquipmentStatuses",
                column: "InventoryEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryEquipmentStatuses_StaffId",
                table: "InventoryEquipmentStatuses",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_PurchaseProposalForms_PurchaseProposalFormId",
                table: "Equipments",
                column: "PurchaseProposalFormId",
                principalTable: "PurchaseProposalForms",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Equipments_EquipmentId",
                table: "RepairRequests",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_PurchaseProposalForms_PurchaseProposalFormId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_Equipments_EquipmentId",
                table: "RepairRequests");

            migrationBuilder.DropTable(
                name: "InventoryEquipmentStatuses");

            migrationBuilder.DropTable(
                name: "InventoryEquipments");

            migrationBuilder.DropTable(
                name: "InventoryDepartments");

            migrationBuilder.RenameColumn(
                name: "EquipmentId",
                table: "RepairRequests",
                newName: "EquimentId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairRequests_EquipmentId",
                table: "RepairRequests",
                newName: "IX_RepairRequests_EquimentId");

            migrationBuilder.RenameColumn(
                name: "PurchaseProposalFormId",
                table: "Equipments",
                newName: "StorageId");

            migrationBuilder.RenameIndex(
                name: "IX_Equipments_PurchaseProposalFormId",
                table: "Equipments",
                newName: "IX_Equipments_StorageId");

            migrationBuilder.CreateTable(
                name: "ScheduleDepartments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false),
                    DepartmentApproveDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExcuteDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InventoryScheduleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleDepartments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleDepartments_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScheduleDepartments_InventorySchedules_InventoryScheduleId",
                        column: x => x.InventoryScheduleId,
                        principalTable: "InventorySchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScheduleDepartments_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScheduleDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleEquipments_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScheduleEquipments_ScheduleDepartments_ScheduleDepartmentId",
                        column: x => x.ScheduleDepartmentId,
                        principalTable: "ScheduleDepartments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleEquipmentStatuses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScheduleEquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleEquipmentStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ScheduleEquipmentStatuses_ScheduleEquipments_ScheduleEquipmentId",
                        column: x => x.ScheduleEquipmentId,
                        principalTable: "ScheduleEquipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ScheduleEquipmentStatuses_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDepartments_DepartmentId",
                table: "ScheduleDepartments",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDepartments_InventoryScheduleId",
                table: "ScheduleDepartments",
                column: "InventoryScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleDepartments_StaffId",
                table: "ScheduleDepartments",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleEquipments_EquipmentId",
                table: "ScheduleEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleEquipments_ScheduleDepartmentId",
                table: "ScheduleEquipments",
                column: "ScheduleDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleEquipmentStatuses_ScheduleEquipmentId",
                table: "ScheduleEquipmentStatuses",
                column: "ScheduleEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ScheduleEquipmentStatuses_StaffId",
                table: "ScheduleEquipmentStatuses",
                column: "StaffId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Storages_StorageId",
                table: "Equipments",
                column: "StorageId",
                principalTable: "Storages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_Equipments_EquimentId",
                table: "RepairRequests",
                column: "EquimentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
