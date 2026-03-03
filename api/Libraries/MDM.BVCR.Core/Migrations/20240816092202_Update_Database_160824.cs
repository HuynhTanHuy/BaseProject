using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Database_160824 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Suppliers_SupplierId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentChecklists",
                table: "EquipmentChecklists");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "Suppliers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Condition",
                table: "GoodsReceivedNoteEquipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "IsHandedOver",
                table: "GoodsReceivedNoteEquipments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsHandedOver",
                table: "GoodsDeliveryNoteEquipments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "AccumulatedDepreciation",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "Equipments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepreciatedTimes",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DepreciationAmountPerTime",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DepreciationRate",
                table: "Equipments",
                type: "decimal(4,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationTimePerYear",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationYears",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "IsOriginalVAT",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OriginalPrice",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherCosts",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "OtherFundingSource",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherFundingSourceAmount",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceAfterVAT",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PriceBeforeVAT",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RemainingValue",
                table: "Equipments",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "TotalDepreciationTimes",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "VAT",
                table: "Equipments",
                type: "decimal(9,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "VATRate",
                table: "Equipments",
                type: "decimal(3,1)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "EquipmentManagements",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "EquipmentManagements",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "EquipmentManagements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "EquipmentManagements",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "Id",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<string>(
                name: "Content",
                table: "EquipmentChecklists",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "EquipmentChecklists",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "Delete",
                table: "EquipmentChecklists",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "EquipmentChecklists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsUsing",
                table: "EquipmentChecklists",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "EquipmentChecklists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "EquipmentChecklists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "Checklists",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteDate",
                table: "Checklists",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeletorId",
                table: "Checklists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatorId",
                table: "Checklists",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentChecklists",
                table: "EquipmentChecklists",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "RepairUnit",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PreviousUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CurrentUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SigningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RenewalDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    From = table.Column<DateTime>(type: "datetime2", nullable: false),
                    To = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsIncludeReplacementParts = table.Column<bool>(type: "bit", nullable: false),
                    IncludeReplacementPartsFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IncludeReplacementPartsTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsValidity = table.Column<bool>(type: "bit", nullable: false),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RepairUnit", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RepairUnit_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RepairUnit_RepairUnit_PreviousUnitId",
                        column: x => x.PreviousUnitId,
                        principalTable: "RepairUnit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_RepairUnit_Suppliers_CurrentUnitId",
                        column: x => x.CurrentUnitId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CreatorId",
                table: "Suppliers",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_DeletorId",
                table: "Suppliers",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_UpdatorId",
                table: "Suppliers",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_CreatorId",
                table: "Equipments",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_DeletorId",
                table: "Equipments",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_UpdatorId",
                table: "Equipments",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentManagements_CreatorId",
                table: "EquipmentManagements",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentManagements_DeletorId",
                table: "EquipmentManagements",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentManagements_UpdatorId",
                table: "EquipmentManagements",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentChecklists_CreatorId",
                table: "EquipmentChecklists",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentChecklists_DeletorId",
                table: "EquipmentChecklists",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentChecklists_EquipmentId",
                table: "EquipmentChecklists",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentChecklists_UpdatorId",
                table: "EquipmentChecklists",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Checklists_CreatorId",
                table: "Checklists",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_Checklists_DeletorId",
                table: "Checklists",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_Checklists_UpdatorId",
                table: "Checklists",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnit_CurrentUnitId",
                table: "RepairUnit",
                column: "CurrentUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnit_EquipmentId",
                table: "RepairUnit",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RepairUnit_PreviousUnitId",
                table: "RepairUnit",
                column: "PreviousUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Suppliers_SupplierId",
                table: "AspNetUsers",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Checklists_AspNetUsers_CreatorId",
                table: "Checklists",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Checklists_AspNetUsers_DeletorId",
                table: "Checklists",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Checklists_AspNetUsers_UpdatorId",
                table: "Checklists",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_CreatorId",
                table: "EquipmentChecklists",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_DeletorId",
                table: "EquipmentChecklists",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_UpdatorId",
                table: "EquipmentChecklists",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_CreatorId",
                table: "EquipmentManagements",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_DeletorId",
                table: "EquipmentManagements",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_UpdatorId",
                table: "EquipmentManagements",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_AspNetUsers_CreatorId",
                table: "Equipments",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_AspNetUsers_DeletorId",
                table: "Equipments",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_AspNetUsers_UpdatorId",
                table: "Equipments",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                column: "InventoryScheduleId",
                principalTable: "InventorySchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatorId",
                table: "Suppliers",
                column: "CreatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_AspNetUsers_DeletorId",
                table: "Suppliers",
                column: "DeletorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_AspNetUsers_UpdatorId",
                table: "Suppliers",
                column: "UpdatorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Suppliers_SupplierId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_Checklists_AspNetUsers_CreatorId",
                table: "Checklists");

            migrationBuilder.DropForeignKey(
                name: "FK_Checklists_AspNetUsers_DeletorId",
                table: "Checklists");

            migrationBuilder.DropForeignKey(
                name: "FK_Checklists_AspNetUsers_UpdatorId",
                table: "Checklists");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_CreatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_DeletorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentChecklists_AspNetUsers_UpdatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_CreatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_DeletorId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_EquipmentManagements_AspNetUsers_UpdatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_AspNetUsers_CreatorId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_AspNetUsers_DeletorId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_AspNetUsers_UpdatorId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_CreatorId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_DeletorId",
                table: "Suppliers");

            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_AspNetUsers_UpdatorId",
                table: "Suppliers");

            migrationBuilder.DropTable(
                name: "RepairUnit");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_CreatorId",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_DeletorId",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_UpdatorId",
                table: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_CreatorId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_DeletorId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_UpdatorId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentManagements_CreatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentManagements_DeletorId",
                table: "EquipmentManagements");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentManagements_UpdatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentChecklists",
                table: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentChecklists_CreatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentChecklists_DeletorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentChecklists_EquipmentId",
                table: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_EquipmentChecklists_UpdatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_Checklists_CreatorId",
                table: "Checklists");

            migrationBuilder.DropIndex(
                name: "IX_Checklists_DeletorId",
                table: "Checklists");

            migrationBuilder.DropIndex(
                name: "IX_Checklists_UpdatorId",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "GoodsReceivedNoteEquipments");

            migrationBuilder.DropColumn(
                name: "IsHandedOver",
                table: "GoodsReceivedNoteEquipments");

            migrationBuilder.DropColumn(
                name: "IsHandedOver",
                table: "GoodsDeliveryNoteEquipments");

            migrationBuilder.DropColumn(
                name: "AccumulatedDepreciation",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciatedTimes",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationAmountPerTime",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationRate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationTimePerYear",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationYears",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "IsOriginalVAT",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "OriginalPrice",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "OtherCosts",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "OtherFundingSource",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "OtherFundingSourceAmount",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "PriceAfterVAT",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "PriceBeforeVAT",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "RemainingValue",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "TotalDepreciationTimes",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "VAT",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "VATRate",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "EquipmentManagements");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "EquipmentManagements");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "EquipmentManagements");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "Content",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "Delete",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "IsUsing",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "EquipmentChecklists");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "DeleteDate",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "DeletorId",
                table: "Checklists");

            migrationBuilder.DropColumn(
                name: "UpdatorId",
                table: "Checklists");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentChecklists",
                table: "EquipmentChecklists",
                columns: new[] { "EquipmentId", "ChecklistId" });

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Suppliers_SupplierId",
                table: "AspNetUsers",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryScheduleStaffs_InventorySchedules_InventoryScheduleId",
                table: "InventoryScheduleStaffs",
                column: "InventoryScheduleId",
                principalTable: "InventorySchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
