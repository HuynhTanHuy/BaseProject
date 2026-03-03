using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_Module_Storages_Lifecycles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Hospitals_HospitalId",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Departments_DepartmentId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Equipments_EquipmentId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Group_GroupId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_Equipments_EquipmentId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_InspectionUnits_PreviousUnitId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_Suppliers_CurrentUnitId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_Equipments_EquipmentId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_MaintenanceUnits_PreviousUnitId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_Suppliers_CurrentUnitId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Places_ParentsId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_AspNetUsers_UserId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Departments_DepartmentId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Group_GroupId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Positions_PositionId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Places_PlaceId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_Equipments_EquipmentId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_Suppliers_CurrentUnitId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_WarrantyUnits_PreviousUnitId",
                table: "WarrantyUnits");

            migrationBuilder.RenameColumn(
                name: "ParentsId",
                table: "Places",
                newName: "ParentId");

            migrationBuilder.RenameIndex(
                name: "IX_Places_ParentsId",
                table: "Places",
                newName: "IX_Places_ParentId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Management",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InventoryScheduleId",
                table: "Staffs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Condition",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "StorageId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GoodsDeliveryNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EquipmentLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotApprovedReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HandoverDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ApprovalStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HandoverStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssigneeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HandoverDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsDeliveryNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Departments_HandoverDepartmentId",
                        column: x => x.HandoverDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Departments_RequestDepartmentId",
                        column: x => x.RequestDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Staffs_ApprovalStaffId",
                        column: x => x.ApprovalStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Staffs_AssigneeId",
                        column: x => x.AssigneeId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Staffs_HandoverStaffId",
                        column: x => x.HandoverStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Storages_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNotes_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceivedNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EquipmentLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotApprovedReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceivingDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HandoverDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RequestDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ApprovalStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HandoverStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AssigneeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    HandoverDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceivedNotes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Departments_HandoverDepartmentId",
                        column: x => x.HandoverDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Departments_RequestDepartmentId",
                        column: x => x.RequestDepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Staffs_ApprovalStaffId",
                        column: x => x.ApprovalStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Staffs_AssigneeId",
                        column: x => x.AssigneeId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Staffs_HandoverStaffId",
                        column: x => x.HandoverStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Storages_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNotes_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InspectionHits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InspectionUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    SupervisingEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Quality = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngineerConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionHits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionHits_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionHits_InspectionUnits_InspectionUnitId",
                        column: x => x.InspectionUnitId,
                        principalTable: "InspectionUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionHits_Staffs_DepartmentStaffId",
                        column: x => x.DepartmentStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InspectionHits_Staffs_SupervisingEngineerId",
                        column: x => x.SupervisingEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventorySchedules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NoticeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LeaderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventorySchedules", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventorySchedules_Staffs_LeaderId",
                        column: x => x.LeaderId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceHits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaintenanceUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    SupervisingEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Quality = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngineerConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceHits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceHits_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHits_MaintenanceUnits_MaintenanceUnitId",
                        column: x => x.MaintenanceUnitId,
                        principalTable: "MaintenanceUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHits_Staffs_DepartmentStaffId",
                        column: x => x.DepartmentStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHits_Staffs_SupervisingEngineerId",
                        column: x => x.SupervisingEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseProposalForms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProposalReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectedProposalReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectedProfileReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProposalStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovalStaffIId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApprovalProfileStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    GroupLeaderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ProposalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentLeaderApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HospitalLeaderApprovedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GroupLeaderApprovedProfileDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentLeaderApprovedProfileDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HospitalLeaderApprovedProfileDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseProposalForms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalForms_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalForms_Staffs_ApprovalProfileStaffId",
                        column: x => x.ApprovalProfileStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalForms_Staffs_ApprovalStaffIId",
                        column: x => x.ApprovalStaffIId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PurchaseProposalForms_Staffs_GroupLeaderId",
                        column: x => x.GroupLeaderId,
                        principalTable: "Staffs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PurchaseProposalForms_Staffs_ProposalStaffId",
                        column: x => x.ProposalStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepairRequests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EquimentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreationStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    ReceiverId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SurveyEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepairRequests_Equipments_EquimentId",
                        column: x => x.EquimentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairRequests_Staffs_CreationStaffId",
                        column: x => x.CreationStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairRequests_Staffs_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairRequests_Staffs_SurveyEngineerId",
                        column: x => x.SurveyEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WarrantyHits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    WarrantyUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    SupervisingEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Quality = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngineerConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarrantyHits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarrantyHits_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarrantyHits_Staffs_DepartmentStaffId",
                        column: x => x.DepartmentStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarrantyHits_Staffs_SupervisingEngineerId",
                        column: x => x.SupervisingEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WarrantyHits_WarrantyUnits_WarrantyUnitId",
                        column: x => x.WarrantyUnitId,
                        principalTable: "WarrantyUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsDeliveryNoteEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsDeliveryNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsDeliveryNoteEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteEquipments_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteEquipments_GoodsDeliveryNotes_GoodsDeliveryNoteId",
                        column: x => x.GoodsDeliveryNoteId,
                        principalTable: "GoodsDeliveryNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceivedNoteEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsReceivedNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceivedNoteEquipments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteEquipments_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteEquipments_GoodsReceivedNotes_GoodsReceivedNoteId",
                        column: x => x.GoodsReceivedNoteId,
                        principalTable: "GoodsReceivedNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleDepartments",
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
                name: "RepairHits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RepairRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Progress = table.Column<int>(type: "int", nullable: false),
                    SupervisingEngineerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EngineerConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DepartmentConfirmationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairHits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepairHits_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairHits_RepairRequests_RepairRequestId",
                        column: x => x.RepairRequestId,
                        principalTable: "RepairRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairHits_Staffs_DepartmentStaffId",
                        column: x => x.DepartmentStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairHits_Staffs_SupervisingEngineerId",
                        column: x => x.SupervisingEngineerId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairHits_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ScheduleEquipments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ScheduleDepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                    ScheduleEquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: false),
                    StaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                name: "IX_Staffs_InventoryScheduleId",
                table: "Staffs",
                column: "InventoryScheduleId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_StorageId",
                table: "Equipments",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteEquipments_EquipmentId",
                table: "GoodsDeliveryNoteEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteEquipments_GoodsDeliveryNoteId",
                table: "GoodsDeliveryNoteEquipments",
                column: "GoodsDeliveryNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_ApprovalStaffId",
                table: "GoodsDeliveryNotes",
                column: "ApprovalStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_AssigneeId",
                table: "GoodsDeliveryNotes",
                column: "AssigneeId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_HandoverDepartmentId",
                table: "GoodsDeliveryNotes",
                column: "HandoverDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_HandoverStaffId",
                table: "GoodsDeliveryNotes",
                column: "HandoverStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_RequestDepartmentId",
                table: "GoodsDeliveryNotes",
                column: "RequestDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_StorageId",
                table: "GoodsDeliveryNotes",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_SupplierId",
                table: "GoodsDeliveryNotes",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteEquipments_EquipmentId",
                table: "GoodsReceivedNoteEquipments",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteEquipments_GoodsReceivedNoteId",
                table: "GoodsReceivedNoteEquipments",
                column: "GoodsReceivedNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_ApprovalStaffId",
                table: "GoodsReceivedNotes",
                column: "ApprovalStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_AssigneeId",
                table: "GoodsReceivedNotes",
                column: "AssigneeId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_HandoverDepartmentId",
                table: "GoodsReceivedNotes",
                column: "HandoverDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_HandoverStaffId",
                table: "GoodsReceivedNotes",
                column: "HandoverStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_RequestDepartmentId",
                table: "GoodsReceivedNotes",
                column: "RequestDepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_StorageId",
                table: "GoodsReceivedNotes",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_SupplierId",
                table: "GoodsReceivedNotes",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_DepartmentStaffId",
                table: "InspectionHits",
                column: "DepartmentStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_EquipmentId",
                table: "InspectionHits",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_InspectionUnitId",
                table: "InspectionHits",
                column: "InspectionUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_SupervisingEngineerId",
                table: "InspectionHits",
                column: "SupervisingEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_InventorySchedules_LeaderId",
                table: "InventorySchedules",
                column: "LeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_DepartmentStaffId",
                table: "MaintenanceHits",
                column: "DepartmentStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_EquipmentId",
                table: "MaintenanceHits",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_MaintenanceUnitId",
                table: "MaintenanceHits",
                column: "MaintenanceUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_SupervisingEngineerId",
                table: "MaintenanceHits",
                column: "SupervisingEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_ApprovalProfileStaffId",
                table: "PurchaseProposalForms",
                column: "ApprovalProfileStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_ApprovalStaffIId",
                table: "PurchaseProposalForms",
                column: "ApprovalStaffIId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_DepartmentId",
                table: "PurchaseProposalForms",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_GroupLeaderId",
                table: "PurchaseProposalForms",
                column: "GroupLeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_ProposalStaffId",
                table: "PurchaseProposalForms",
                column: "ProposalStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_DepartmentStaffId",
                table: "RepairHits",
                column: "DepartmentStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_EquipmentId",
                table: "RepairHits",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_RepairRequestId",
                table: "RepairHits",
                column: "RepairRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_SupervisingEngineerId",
                table: "RepairHits",
                column: "SupervisingEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_SupplierId",
                table: "RepairHits",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_CreationStaffId",
                table: "RepairRequests",
                column: "CreationStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_EquimentId",
                table: "RepairRequests",
                column: "EquimentId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_ReceiverId",
                table: "RepairRequests",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_SurveyEngineerId",
                table: "RepairRequests",
                column: "SurveyEngineerId");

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

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyHits_DepartmentStaffId",
                table: "WarrantyHits",
                column: "DepartmentStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyHits_EquipmentId",
                table: "WarrantyHits",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyHits_SupervisingEngineerId",
                table: "WarrantyHits",
                column: "SupervisingEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyHits_WarrantyUnitId",
                table: "WarrantyHits",
                column: "WarrantyUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Hospitals_HospitalId",
                table: "Departments",
                column: "HospitalId",
                principalTable: "Hospitals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Departments_DepartmentId",
                table: "EquipmentManagements",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Equipments_EquipmentId",
                table: "EquipmentManagements",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Group_GroupId",
                table: "EquipmentManagements",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                table: "Equipments",
                column: "EquipmentTypeId",
                principalTable: "EquipmentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Storages_StorageId",
                table: "Equipments",
                column: "StorageId",
                principalTable: "Storages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_Equipments_EquipmentId",
                table: "InspectionUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_InspectionUnits_PreviousUnitId",
                table: "InspectionUnits",
                column: "PreviousUnitId",
                principalTable: "InspectionUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_Suppliers_CurrentUnitId",
                table: "InspectionUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_Equipments_EquipmentId",
                table: "MaintenanceUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_MaintenanceUnits_PreviousUnitId",
                table: "MaintenanceUnits",
                column: "PreviousUnitId",
                principalTable: "MaintenanceUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_Suppliers_CurrentUnitId",
                table: "MaintenanceUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Places_ParentId",
                table: "Places",
                column: "ParentId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_AspNetUsers_UserId",
                table: "Staffs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Departments_DepartmentId",
                table: "Staffs",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Group_GroupId",
                table: "Staffs",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_InventorySchedules_InventoryScheduleId",
                table: "Staffs",
                column: "InventoryScheduleId",
                principalTable: "InventorySchedules",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Positions_PositionId",
                table: "Staffs",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Places_PlaceId",
                table: "Suppliers",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_Equipments_EquipmentId",
                table: "WarrantyUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_Suppliers_CurrentUnitId",
                table: "WarrantyUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_WarrantyUnits_PreviousUnitId",
                table: "WarrantyUnits",
                column: "PreviousUnitId",
                principalTable: "WarrantyUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Hospitals_HospitalId",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Departments_DepartmentId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Equipments_EquipmentId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Group_GroupId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Storages_StorageId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_Equipments_EquipmentId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_InspectionUnits_PreviousUnitId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_Suppliers_CurrentUnitId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_Equipments_EquipmentId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_MaintenanceUnits_PreviousUnitId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_Suppliers_CurrentUnitId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Places_ParentId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_AspNetUsers_UserId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Departments_DepartmentId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Group_GroupId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_InventorySchedules_InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Staffs_Positions_PositionId",
                table: "Staffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_Places_PlaceId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_Equipments_EquipmentId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_Suppliers_CurrentUnitId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_WarrantyUnits_PreviousUnitId",
                table: "WarrantyUnits");

            migrationBuilder.DropTable(
                name: "GoodsDeliveryNoteEquipments");

            migrationBuilder.DropTable(
                name: "GoodsReceivedNoteEquipments");

            migrationBuilder.DropTable(
                name: "InspectionHits");

            migrationBuilder.DropTable(
                name: "MaintenanceHits");

            migrationBuilder.DropTable(
                name: "PurchaseProposalForms");

            migrationBuilder.DropTable(
                name: "RepairHits");

            migrationBuilder.DropTable(
                name: "ScheduleEquipmentStatuses");

            migrationBuilder.DropTable(
                name: "WarrantyHits");

            migrationBuilder.DropTable(
                name: "GoodsDeliveryNotes");

            migrationBuilder.DropTable(
                name: "GoodsReceivedNotes");

            migrationBuilder.DropTable(
                name: "RepairRequests");

            migrationBuilder.DropTable(
                name: "ScheduleEquipments");

            migrationBuilder.DropTable(
                name: "ScheduleDepartments");

            migrationBuilder.DropTable(
                name: "InventorySchedules");

            migrationBuilder.DropIndex(
                name: "IX_Staffs_InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_StorageId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "InventoryScheduleId",
                table: "Staffs");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "StorageId",
                table: "Equipments");

            migrationBuilder.RenameColumn(
                name: "ParentId",
                table: "Places",
                newName: "ParentsId");

            migrationBuilder.RenameIndex(
                name: "IX_Places_ParentId",
                table: "Places",
                newName: "IX_Places_ParentsId");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Management",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Storages",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Hospitals_HospitalId",
                table: "Departments",
                column: "HospitalId",
                principalTable: "Hospitals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Departments_DepartmentId",
                table: "EquipmentManagements",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Equipments_EquipmentId",
                table: "EquipmentManagements",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Group_GroupId",
                table: "EquipmentManagements",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentTypes_EquipmentTypeId",
                table: "Equipments",
                column: "EquipmentTypeId",
                principalTable: "EquipmentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_Equipments_EquipmentId",
                table: "InspectionUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_InspectionUnits_PreviousUnitId",
                table: "InspectionUnits",
                column: "PreviousUnitId",
                principalTable: "InspectionUnits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_Suppliers_CurrentUnitId",
                table: "InspectionUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_Equipments_EquipmentId",
                table: "MaintenanceUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_MaintenanceUnits_PreviousUnitId",
                table: "MaintenanceUnits",
                column: "PreviousUnitId",
                principalTable: "MaintenanceUnits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_Suppliers_CurrentUnitId",
                table: "MaintenanceUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Places_ParentsId",
                table: "Places",
                column: "ParentsId",
                principalTable: "Places",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_AspNetUsers_UserId",
                table: "Staffs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Departments_DepartmentId",
                table: "Staffs",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Group_GroupId",
                table: "Staffs",
                column: "GroupId",
                principalTable: "Group",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Staffs_Positions_PositionId",
                table: "Staffs",
                column: "PositionId",
                principalTable: "Positions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_Places_PlaceId",
                table: "Suppliers",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_Equipments_EquipmentId",
                table: "WarrantyUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_Suppliers_CurrentUnitId",
                table: "WarrantyUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_WarrantyUnits_PreviousUnitId",
                table: "WarrantyUnits",
                column: "PreviousUnitId",
                principalTable: "WarrantyUnits",
                principalColumn: "Id");
        }
    }
}
