using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Database_060924 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_ApprovalStaffIId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnit_Equipments_EquipmentId",
                table: "RepairUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnit_RepairUnit_PreviousUnitId",
                table: "RepairUnit");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnit_Suppliers_CurrentUnitId",
                table: "RepairUnit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RepairUnit",
                table: "RepairUnit");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "CreationDate",
                table: "GoodsDeliveryNotes");

            migrationBuilder.RenameTable(
                name: "RepairUnit",
                newName: "RepairUnits");

            migrationBuilder.RenameColumn(
                name: "RenewalDate",
                table: "WarrantyUnits",
                newName: "DeleteDate");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "RepairRequests",
                newName: "SurveyContent");

            migrationBuilder.RenameColumn(
                name: "ApprovalStaffIId",
                table: "PurchaseProposalForms",
                newName: "UpdatorId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalForms_ApprovalStaffIId",
                table: "PurchaseProposalForms",
                newName: "IX_PurchaseProposalForms_UpdatorId");

            migrationBuilder.RenameColumn(
                name: "RenewalDate",
                table: "MaintenanceUnits",
                newName: "DeleteDate");

            migrationBuilder.RenameColumn(
                name: "InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                newName: "InventoryDepartmentId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryScheduleStaffs_InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                newName: "IX_InventoryScheduleStaffs_InventoryDepartmentId");

            migrationBuilder.RenameColumn(
                name: "RenewalDate",
                table: "InspectionUnits",
                newName: "DeleteDate");

            migrationBuilder.RenameColumn(
                name: "ReceivingDate",
                table: "GoodsDeliveryNotes",
                newName: "ReleasingDate");

            migrationBuilder.RenameColumn(
                name: "CodeName",
                table: "Equipments",
                newName: "CodeFPT");

            migrationBuilder.RenameColumn(
                name: "RenewalDate",
                table: "RepairUnits",
                newName: "DeleteDate");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnit_PreviousUnitId",
                table: "RepairUnits",
                newName: "IX_RepairUnits_PreviousUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnit_EquipmentId",
                table: "RepairUnits",
                newName: "IX_RepairUnits_EquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnit_CurrentUnitId",
                table: "RepairUnits",
                newName: "IX_RepairUnits_CurrentUnitId");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "WarrantyUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "WarrantyUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "WarrantyUnits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "WarrantyUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "GoodsDeliveryNoteId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasPurchaseDocument",
                table: "RepairRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "InspectionHitId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsOutsource",
                table: "RepairRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "MaintenanceHitId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaterialsRequiredForPurchase",
                table: "RepairRequests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Review",
                table: "RepairRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "SurveyDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "RepairRequests",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "RepairHits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "RepairHits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "RepairHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quality",
                table: "RepairHits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "RepairHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovalStaffId",
                table: "PurchaseProposalForms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "PurchaseProposalForms",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "PurchaseProposalForms",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "PurchaseProposalForms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EngineerId",
                table: "PurchaseProposalForms",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "MaintenanceUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "MaintenanceUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "MaintenanceUnits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "MaintenanceUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "MaintenanceHits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "MaintenanceHits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "MaintenanceHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RepairRequestId",
                table: "MaintenanceHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "MaintenanceHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "InventorySchedules",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "InventorySchedules",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "InventorySchedules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "InventorySchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "InventorySchedules",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "InspectionUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "InspectionUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "InspectionUnits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "InspectionUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "InspectionHits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "InspectionHits",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "InspectionHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RepairRequestId",
                table: "InspectionHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "InspectionHits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "GoodsReceivedNotes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "GoodsReceivedNotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "GoodsReceivedNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "GoodsReceivedNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "GoodsReceivedNoteEquipments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "GoodsDeliveryNotes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RepairRequestId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "GoodsDeliveryNoteEquipments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<bool>(
                name: "IsOriginalVAT",
                table: "Equipments",
                type: "bit",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(11,0)");

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "Equipments",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "IsPending",
                table: "Equipments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "StorageId",
                table: "EquipmentManagements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "ChecklistId",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "RepairUnits",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "RepairUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Number",
                table: "RepairUnits",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "RepairUnits",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RepairUnits",
                table: "RepairUnits",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ConsumableMaterialGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConsumableMaterialGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Extension = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Path = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Files", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Files_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Files_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Files_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceHitChecklists",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaintenanceHitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentChecklistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsChecked = table.Column<bool>(type: "bit", nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceHitChecklists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceHitChecklists_EquipmentChecklists_EquipmentChecklistId",
                        column: x => x.EquipmentChecklistId,
                        principalTable: "EquipmentChecklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaintenanceHitChecklists_MaintenanceHits_MaintenanceHitId",
                        column: x => x.MaintenanceHitId,
                        principalTable: "MaintenanceHits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConsumableMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CodeFPT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Serial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManufacturingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FactoryExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceBeforeVAT = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(9,0)", nullable: false),
                    PriceAfterVAT = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    PendingQuantity = table.Column<int>(type: "int", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    IsIncludedWithEquipment = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ConsumableMaterialGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_ConsumableMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_ConsumableMaterialGroups_ConsumableMaterialGroupId",
                        column: x => x.ConsumableMaterialGroupId,
                        principalTable: "ConsumableMaterialGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_Staffs_ManagementId",
                        column: x => x.ManagementId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_Storages_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ConsumableMaterials_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentFiles_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentFiles_Files_UploadFileId",
                        column: x => x.UploadFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RepairRequestFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UploadFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RepairRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairRequestFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepairRequestFiles_Files_UploadFileId",
                        column: x => x.UploadFileId,
                        principalTable: "Files",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_RepairRequestFiles_RepairRequests_RepairRequestId",
                        column: x => x.RepairRequestId,
                        principalTable: "RepairRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CodeFPT = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Serial = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ManufacturingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FactoryExitDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PriceBeforeVAT = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(9,0)", nullable: false),
                    PriceAfterVAT = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    IsIncludedWithEquipment = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    MaterialGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: true),
                    IsPending = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_Materials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Materials_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Materials_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Materials_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Materials_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Materials_MaterialGroups_MaterialGroupId",
                        column: x => x.MaterialGroupId,
                        principalTable: "MaterialGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsDeliveryNoteConsumableMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsDeliveryNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumableMaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    IsHandedOver = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsDeliveryNoteConsumableMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteConsumableMaterials_ConsumableMaterials_ConsumableMaterialId",
                        column: x => x.ConsumableMaterialId,
                        principalTable: "ConsumableMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteConsumableMaterials_GoodsDeliveryNotes_GoodsDeliveryNoteId",
                        column: x => x.GoodsDeliveryNoteId,
                        principalTable: "GoodsDeliveryNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceivedNoteConsumableMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsReceivedNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ConsumableMaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    IsHandedOver = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceivedNoteConsumableMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteConsumableMaterials_ConsumableMaterials_ConsumableMaterialId",
                        column: x => x.ConsumableMaterialId,
                        principalTable: "ConsumableMaterials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteConsumableMaterials_GoodsReceivedNotes_GoodsReceivedNoteId",
                        column: x => x.GoodsReceivedNoteId,
                        principalTable: "GoodsReceivedNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsDeliveryNoteMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsDeliveryNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: true),
                    IsHandedOver = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsDeliveryNoteMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteMaterials_GoodsDeliveryNotes_GoodsDeliveryNoteId",
                        column: x => x.GoodsDeliveryNoteId,
                        principalTable: "GoodsDeliveryNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsDeliveryNoteMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceivedNoteMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GoodsReceivedNoteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Condition = table.Column<int>(type: "int", nullable: true),
                    IsHandedOver = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceivedNoteMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteMaterials_GoodsReceivedNotes_GoodsReceivedNoteId",
                        column: x => x.GoodsReceivedNoteId,
                        principalTable: "GoodsReceivedNotes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GoodsReceivedNoteMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaterialManagements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DepartmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsingStaffId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    StorageId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_MaterialManagements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialManagements_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Groups_GroupId",
                        column: x => x.GroupId,
                        principalTable: "Groups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Staffs_ManagementId",
                        column: x => x.ManagementId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Staffs_UsingStaffId",
                        column: x => x.UsingStaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MaterialManagements_Storages_StorageId",
                        column: x => x.StorageId,
                        principalTable: "Storages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PlanningMaterials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RepairRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaterialId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDelivered = table.Column<bool>(type: "bit", nullable: false),
                    IsUsed = table.Column<bool>(type: "bit", nullable: false),
                    IsReturnedToStorage = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanningMaterials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanningMaterials_Materials_MaterialId",
                        column: x => x.MaterialId,
                        principalTable: "Materials",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlanningMaterials_RepairRequests_RepairRequestId",
                        column: x => x.RepairRequestId,
                        principalTable: "RepairRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyUnits_CreatorId",
                table: "WarrantyUnits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyUnits_DeletorId",
                table: "WarrantyUnits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_WarrantyUnits_UpdatorId",
                table: "WarrantyUnits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_CreatorId",
                table: "RepairRequests",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_DeletorId",
                table: "RepairRequests",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_GoodsDeliveryNoteId",
                table: "RepairRequests",
                column: "GoodsDeliveryNoteId",
                unique: true,
                filter: "[GoodsDeliveryNoteId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_InspectionHitId",
                table: "RepairRequests",
                column: "InspectionHitId",
                unique: true,
                filter: "[InspectionHitId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_MaintenanceHitId",
                table: "RepairRequests",
                column: "MaintenanceHitId",
                unique: true,
                filter: "[MaintenanceHitId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequests_UpdatorId",
                table: "RepairRequests",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_CreatorId",
                table: "RepairHits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_DeletorId",
                table: "RepairHits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairHits_UpdatorId",
                table: "RepairHits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_ApprovalStaffId",
                table: "PurchaseProposalForms",
                column: "ApprovalStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_CreatorId",
                table: "PurchaseProposalForms",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_DeletorId",
                table: "PurchaseProposalForms",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseProposalForms_EngineerId",
                table: "PurchaseProposalForms",
                column: "EngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceUnits_CreatorId",
                table: "MaintenanceUnits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceUnits_DeletorId",
                table: "MaintenanceUnits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceUnits_UpdatorId",
                table: "MaintenanceUnits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_CreatorId",
                table: "MaintenanceHits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_DeletorId",
                table: "MaintenanceHits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHits_UpdatorId",
                table: "MaintenanceHits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InventorySchedules_CreatorId",
                table: "InventorySchedules",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InventorySchedules_DeletorId",
                table: "InventorySchedules",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_InventorySchedules_UpdatorId",
                table: "InventorySchedules",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionUnits_CreatorId",
                table: "InspectionUnits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionUnits_DeletorId",
                table: "InspectionUnits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionUnits_UpdatorId",
                table: "InspectionUnits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_CreatorId",
                table: "InspectionHits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_DeletorId",
                table: "InspectionHits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionHits_UpdatorId",
                table: "InspectionHits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_CreatorId",
                table: "GoodsReceivedNotes",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_DeletorId",
                table: "GoodsReceivedNotes",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_UpdatorId",
                table: "GoodsReceivedNotes",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_CreatorId",
                table: "GoodsDeliveryNotes",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_DeletorId",
                table: "GoodsDeliveryNotes",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_UpdatorId",
                table: "GoodsDeliveryNotes",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentManagements_StorageId",
                table: "EquipmentManagements",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnits_CreatorId",
                table: "RepairUnits",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnits_DeletorId",
                table: "RepairUnits",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnits_UpdatorId",
                table: "RepairUnits",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_ConsumableMaterialGroupId",
                table: "ConsumableMaterials",
                column: "ConsumableMaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_CreatorId",
                table: "ConsumableMaterials",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_DeletorId",
                table: "ConsumableMaterials",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_EquipmentId",
                table: "ConsumableMaterials",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_GroupId",
                table: "ConsumableMaterials",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_ManagementId",
                table: "ConsumableMaterials",
                column: "ManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_StorageId",
                table: "ConsumableMaterials",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_SupplierId",
                table: "ConsumableMaterials",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_ConsumableMaterials_UpdatorId",
                table: "ConsumableMaterials",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentFiles_EquipmentId",
                table: "EquipmentFiles",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentFiles_UploadFileId",
                table: "EquipmentFiles",
                column: "UploadFileId");

            migrationBuilder.CreateIndex(
                name: "IX_Files_CreatorId",
                table: "Files",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Files_DeletorId",
                table: "Files",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Files_UpdatorId",
                table: "Files",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteConsumableMaterials_ConsumableMaterialId",
                table: "GoodsDeliveryNoteConsumableMaterials",
                column: "ConsumableMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteConsumableMaterials_GoodsDeliveryNoteId",
                table: "GoodsDeliveryNoteConsumableMaterials",
                column: "GoodsDeliveryNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteMaterials_GoodsDeliveryNoteId",
                table: "GoodsDeliveryNoteMaterials",
                column: "GoodsDeliveryNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNoteMaterials_MaterialId",
                table: "GoodsDeliveryNoteMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteConsumableMaterials_ConsumableMaterialId",
                table: "GoodsReceivedNoteConsumableMaterials",
                column: "ConsumableMaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteConsumableMaterials_GoodsReceivedNoteId",
                table: "GoodsReceivedNoteConsumableMaterials",
                column: "GoodsReceivedNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteMaterials_GoodsReceivedNoteId",
                table: "GoodsReceivedNoteMaterials",
                column: "GoodsReceivedNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNoteMaterials_MaterialId",
                table: "GoodsReceivedNoteMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHitChecklists_EquipmentChecklistId",
                table: "MaintenanceHitChecklists",
                column: "EquipmentChecklistId");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceHitChecklists_MaintenanceHitId",
                table: "MaintenanceHitChecklists",
                column: "MaintenanceHitId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_CreatorId",
                table: "MaterialManagements",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_DeletorId",
                table: "MaterialManagements",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_DepartmentId",
                table: "MaterialManagements",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_GroupId",
                table: "MaterialManagements",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_ManagementId",
                table: "MaterialManagements",
                column: "ManagementId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_MaterialId",
                table: "MaterialManagements",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_StorageId",
                table: "MaterialManagements",
                column: "StorageId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_UpdatorId",
                table: "MaterialManagements",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialManagements_UsingStaffId",
                table: "MaterialManagements",
                column: "UsingStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_CreatorId",
                table: "Materials",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_DeletorId",
                table: "Materials",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_EquipmentId",
                table: "Materials",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_MaterialGroupId",
                table: "Materials",
                column: "MaterialGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_UpdatorId",
                table: "Materials",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanningMaterials_MaterialId",
                table: "PlanningMaterials",
                column: "MaterialId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanningMaterials_RepairRequestId",
                table: "PlanningMaterials",
                column: "RepairRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequestFiles_RepairRequestId",
                table: "RepairRequestFiles",
                column: "RepairRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairRequestFiles_UploadFileId",
                table: "RepairRequestFiles",
                column: "UploadFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_Storages_StorageId",
                table: "EquipmentManagements",
                column: "StorageId",
                principalTable: "Storages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments",
                column: "ParentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_CreatorId",
                table: "GoodsDeliveryNotes",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_DeletorId",
                table: "GoodsDeliveryNotes",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_UpdatorId",
                table: "GoodsDeliveryNotes",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_CreatorId",
                table: "GoodsReceivedNotes",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_DeletorId",
                table: "GoodsReceivedNotes",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_UpdatorId",
                table: "GoodsReceivedNotes",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionHits_AspNetUsers_CreatorId",
                table: "InspectionHits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionHits_AspNetUsers_DeletorId",
                table: "InspectionHits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionHits_AspNetUsers_UpdatorId",
                table: "InspectionHits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_CreatorId",
                table: "InspectionUnits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_DeletorId",
                table: "InspectionUnits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_UpdatorId",
                table: "InspectionUnits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_CreatorId",
                table: "InventorySchedules",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_DeletorId",
                table: "InventorySchedules",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_UpdatorId",
                table: "InventorySchedules",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryScheduleStaffs_InventoryDepartments_InventoryDepartmentId",
                table: "InventoryScheduleStaffs",
                column: "InventoryDepartmentId",
                principalTable: "InventoryDepartments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_CreatorId",
                table: "MaintenanceHits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_DeletorId",
                table: "MaintenanceHits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_UpdatorId",
                table: "MaintenanceHits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_CreatorId",
                table: "MaintenanceUnits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_DeletorId",
                table: "MaintenanceUnits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_UpdatorId",
                table: "MaintenanceUnits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_CreatorId",
                table: "PurchaseProposalForms",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_DeletorId",
                table: "PurchaseProposalForms",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_UpdatorId",
                table: "PurchaseProposalForms",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_ApprovalStaffId",
                table: "PurchaseProposalForms",
                column: "ApprovalStaffId",
                principalTable: "Staffs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_EngineerId",
                table: "PurchaseProposalForms",
                column: "EngineerId",
                principalTable: "Staffs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_AspNetUsers_DeletorId",
                table: "RepairHits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_AspNetUsers_UpdatorId",
                table: "RepairHits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_AspNetUsers_DeletorId",
                table: "RepairRequests",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_AspNetUsers_UpdatorId",
                table: "RepairRequests",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_GoodsDeliveryNotes_GoodsDeliveryNoteId",
                table: "RepairRequests",
                column: "GoodsDeliveryNoteId",
                principalTable: "GoodsDeliveryNotes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_InspectionHits_InspectionHitId",
                table: "RepairRequests",
                column: "InspectionHitId",
                principalTable: "InspectionHits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairRequests_MaintenanceHits_MaintenanceHitId",
                table: "RepairRequests",
                column: "MaintenanceHitId",
                principalTable: "MaintenanceHits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_AspNetUsers_CreatorId",
                table: "RepairUnits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_AspNetUsers_DeletorId",
                table: "RepairUnits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_AspNetUsers_UpdatorId",
                table: "RepairUnits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_Equipments_EquipmentId",
                table: "RepairUnits",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_RepairUnits_PreviousUnitId",
                table: "RepairUnits",
                column: "PreviousUnitId",
                principalTable: "RepairUnits",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnits_Suppliers_CurrentUnitId",
                table: "RepairUnits",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_CreatorId",
                table: "WarrantyUnits",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_DeletorId",
                table: "WarrantyUnits",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_UpdatorId",
                table: "WarrantyUnits",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_Storages_StorageId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_CreatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_DeletorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsDeliveryNotes_AspNetUsers_UpdatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_CreatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_DeletorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceivedNotes_AspNetUsers_UpdatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionHits_AspNetUsers_CreatorId",
                table: "InspectionHits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionHits_AspNetUsers_DeletorId",
                table: "InspectionHits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionHits_AspNetUsers_UpdatorId",
                table: "InspectionHits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_CreatorId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_DeletorId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionUnits_AspNetUsers_UpdatorId",
                table: "InspectionUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_CreatorId",
                table: "InventorySchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_DeletorId",
                table: "InventorySchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_InventorySchedules_AspNetUsers_UpdatorId",
                table: "InventorySchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryScheduleStaffs_InventoryDepartments_InventoryDepartmentId",
                table: "InventoryScheduleStaffs");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_CreatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_DeletorId",
                table: "MaintenanceHits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceHits_AspNetUsers_UpdatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_CreatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_DeletorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceUnits_AspNetUsers_UpdatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_CreatorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_DeletorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_AspNetUsers_UpdatorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_ApprovalStaffId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_EngineerId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_AspNetUsers_CreatorId",
                table: "RepairHits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_AspNetUsers_DeletorId",
                table: "RepairHits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_AspNetUsers_UpdatorId",
                table: "RepairHits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_AspNetUsers_CreatorId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_AspNetUsers_DeletorId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_AspNetUsers_UpdatorId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_GoodsDeliveryNotes_GoodsDeliveryNoteId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_InspectionHits_InspectionHitId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairRequests_MaintenanceHits_MaintenanceHitId",
                table: "RepairRequests");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_AspNetUsers_CreatorId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_AspNetUsers_DeletorId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_AspNetUsers_UpdatorId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_Equipments_EquipmentId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_RepairUnits_PreviousUnitId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_RepairUnits_Suppliers_CurrentUnitId",
                table: "RepairUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_CreatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_DeletorId",
                table: "WarrantyUnits");

            migrationBuilder.DropForeignKey(
                name: "FK_WarrantyUnits_AspNetUsers_UpdatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropTable(
                name: "EquipmentFiles");

            migrationBuilder.DropTable(
                name: "GoodsDeliveryNoteConsumableMaterials");

            migrationBuilder.DropTable(
                name: "GoodsDeliveryNoteMaterials");

            migrationBuilder.DropTable(
                name: "GoodsReceivedNoteConsumableMaterials");

            migrationBuilder.DropTable(
                name: "GoodsReceivedNoteMaterials");

            migrationBuilder.DropTable(
                name: "MaintenanceHitChecklists");

            migrationBuilder.DropTable(
                name: "MaterialManagements");

            migrationBuilder.DropTable(
                name: "PlanningMaterials");

            migrationBuilder.DropTable(
                name: "RepairRequestFiles");

            migrationBuilder.DropTable(
                name: "ConsumableMaterials");

            migrationBuilder.DropTable(
                name: "Materials");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "ConsumableMaterialGroups");

            migrationBuilder.DropTable(
                name: "MaterialGroups");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyUnits_CreatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyUnits_DeletorId",
                table: "WarrantyUnits");

            migrationBuilder.DropIndex(
                name: "IX_WarrantyUnits_UpdatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_CreatorId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_DeletorId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_GoodsDeliveryNoteId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_InspectionHitId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_MaintenanceHitId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairRequests_UpdatorId",
                table: "RepairRequests");

            migrationBuilder.DropIndex(
                name: "IX_RepairHits_CreatorId",
                table: "RepairHits");

            migrationBuilder.DropIndex(
                name: "IX_RepairHits_DeletorId",
                table: "RepairHits");

            migrationBuilder.DropIndex(
                name: "IX_RepairHits_UpdatorId",
                table: "RepairHits");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseProposalForms_ApprovalStaffId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseProposalForms_CreatorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseProposalForms_DeletorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseProposalForms_EngineerId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceUnits_CreatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceUnits_DeletorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceUnits_UpdatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceHits_CreatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceHits_DeletorId",
                table: "MaintenanceHits");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceHits_UpdatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropIndex(
                name: "IX_InventorySchedules_CreatorId",
                table: "InventorySchedules");

            migrationBuilder.DropIndex(
                name: "IX_InventorySchedules_DeletorId",
                table: "InventorySchedules");

            migrationBuilder.DropIndex(
                name: "IX_InventorySchedules_UpdatorId",
                table: "InventorySchedules");

            migrationBuilder.DropIndex(
                name: "IX_InspectionUnits_CreatorId",
                table: "InspectionUnits");

            migrationBuilder.DropIndex(
                name: "IX_InspectionUnits_DeletorId",
                table: "InspectionUnits");

            migrationBuilder.DropIndex(
                name: "IX_InspectionUnits_UpdatorId",
                table: "InspectionUnits");

            migrationBuilder.DropIndex(
                name: "IX_InspectionHits_CreatorId",
                table: "InspectionHits");

            migrationBuilder.DropIndex(
                name: "IX_InspectionHits_DeletorId",
                table: "InspectionHits");

            migrationBuilder.DropIndex(
                name: "IX_InspectionHits_UpdatorId",
                table: "InspectionHits");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceivedNotes_CreatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceivedNotes_DeletorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceivedNotes_UpdatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsDeliveryNotes_CreatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsDeliveryNotes_DeletorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsDeliveryNotes_UpdatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentManagements_StorageId",
                table: "EquipmentManagements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RepairUnits",
                table: "RepairUnits");

            migrationBuilder.DropIndex(
                name: "IX_RepairUnits_CreatorId",
                table: "RepairUnits");

            migrationBuilder.DropIndex(
                name: "IX_RepairUnits_DeletorId",
                table: "RepairUnits");

            migrationBuilder.DropIndex(
                name: "IX_RepairUnits_UpdatorId",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "WarrantyUnits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "GoodsDeliveryNoteId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "HasPurchaseDocument",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "InspectionHitId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "IsOutsource",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "MaintenanceHitId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "MaterialsRequiredForPurchase",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "Review",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "SurveyDate",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "RepairRequests");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "RepairHits");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "RepairHits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "RepairHits");

            migrationBuilder.DropColumn(
                name: "Quality",
                table: "RepairHits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "RepairHits");

            migrationBuilder.DropColumn(
                name: "ApprovalStaffId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "PurchaseProposalForms");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropColumn(
                name: "EngineerId",
                table: "PurchaseProposalForms");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "MaintenanceUnits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "MaintenanceHits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "MaintenanceHits");

            migrationBuilder.DropColumn(
                name: "RepairRequestId",
                table: "MaintenanceHits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "MaintenanceHits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "InventorySchedules");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "InspectionUnits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "InspectionHits");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "InspectionHits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "InspectionHits");

            migrationBuilder.DropColumn(
                name: "RepairRequestId",
                table: "InspectionHits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "InspectionHits");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "RepairRequestId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "IsPending",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "StorageId",
                table: "EquipmentManagements");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "Number",
                table: "RepairUnits");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "RepairUnits");

            migrationBuilder.RenameTable(
                name: "RepairUnits",
                newName: "RepairUnit");

            migrationBuilder.RenameColumn(
                name: "DeleteDate",
                table: "WarrantyUnits",
                newName: "RenewalDate");

            migrationBuilder.RenameColumn(
                name: "SurveyContent",
                table: "RepairRequests",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "UpdatorId",
                table: "PurchaseProposalForms",
                newName: "ApprovalStaffIId");

            migrationBuilder.RenameIndex(
                name: "IX_PurchaseProposalForms_UpdatorId",
                table: "PurchaseProposalForms",
                newName: "IX_PurchaseProposalForms_ApprovalStaffIId");

            migrationBuilder.RenameColumn(
                name: "DeleteDate",
                table: "MaintenanceUnits",
                newName: "RenewalDate");

            migrationBuilder.RenameColumn(
                name: "InventoryDepartmentId",
                table: "InventoryScheduleStaffs",
                newName: "InventoryScheduleId");

            migrationBuilder.RenameIndex(
                name: "IX_InventoryScheduleStaffs_InventoryDepartmentId",
                table: "InventoryScheduleStaffs",
                newName: "IX_InventoryScheduleStaffs_InventoryScheduleId");

            migrationBuilder.RenameColumn(
                name: "DeleteDate",
                table: "InspectionUnits",
                newName: "RenewalDate");

            migrationBuilder.RenameColumn(
                name: "ReleasingDate",
                table: "GoodsDeliveryNotes",
                newName: "ReceivingDate");

            migrationBuilder.RenameColumn(
                name: "CodeFPT",
                table: "Equipments",
                newName: "CodeName");

            migrationBuilder.RenameColumn(
                name: "DeleteDate",
                table: "RepairUnit",
                newName: "RenewalDate");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnits_PreviousUnitId",
                table: "RepairUnit",
                newName: "IX_RepairUnit_PreviousUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnits_EquipmentId",
                table: "RepairUnit",
                newName: "IX_RepairUnit_EquipmentId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairUnits_CurrentUnitId",
                table: "RepairUnit",
                newName: "IX_RepairUnit_CurrentUnitId");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "RepairRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "InventorySchedules",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "GoodsReceivedNotes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "GoodsReceivedNoteEquipments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreationDate",
                table: "GoodsDeliveryNotes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "GoodsDeliveryNoteEquipments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "IsOriginalVAT",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "Condition",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "ChecklistId",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_RepairUnit",
                table: "RepairUnit",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments",
                column: "ParentId",
                principalTable: "Equipments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                column: "InventoryScheduleId",
                principalTable: "InventorySchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseProposalForms_Staffs_ApprovalStaffIId",
                table: "PurchaseProposalForms",
                column: "ApprovalStaffIId",
                principalTable: "Staffs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnit_Equipments_EquipmentId",
                table: "RepairUnit",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnit_RepairUnit_PreviousUnitId",
                table: "RepairUnit",
                column: "PreviousUnitId",
                principalTable: "RepairUnit",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairUnit_Suppliers_CurrentUnitId",
                table: "RepairUnit",
                column: "CurrentUnitId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
