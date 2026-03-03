using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_BiddingPackage_Update_GroupTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "GoodsDeliveryNotes");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Suppliers",
                type: "nvarchar(15)",
                maxLength: 15,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MaterialGroups",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "MaterialGroups",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AddColumn<decimal>(
                name: "DepreciationRate",
                table: "MaterialGroups",
                type: "decimal(4,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationTimePerYear",
                table: "MaterialGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationYears",
                table: "MaterialGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalDepreciationTimes",
                table: "MaterialGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "MaterialGroups",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TypeId",
                table: "GoodsReceivedNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TypeId",
                table: "GoodsDeliveryNotes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BiddingPackageItemId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CodeBHYT",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "EquipmentGroups",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<decimal>(
                name: "DepreciationRate",
                table: "EquipmentGroups",
                type: "decimal(4,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationTimePerYear",
                table: "EquipmentGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DepreciationYears",
                table: "EquipmentGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalDepreciationTimes",
                table: "EquipmentGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "EquipmentGroups",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ConsumableMaterialGroups",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "ConsumableMaterialGroups",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BiddingPackages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DecisionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContractNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DecisionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ContractDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_BiddingPackages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiddingPackages_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BiddingPackages_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackages_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackages_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExpenseGroups",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoodsDeliveryNoteTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsWithSupplier = table.Column<bool>(type: "bit", nullable: false),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsDeliveryNoteTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GoodsReceivedNoteTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsWithSupplier = table.Column<bool>(type: "bit", nullable: false),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GoodsReceivedNoteTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BiddingPackageItems",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BiddingPackageId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EquipmentGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(9,0)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(11,0)", nullable: false),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Manufacturer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_BiddingPackageItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BiddingPackageItems_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BiddingPackageItems_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackageItems_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BiddingPackageItems_BiddingPackages_BiddingPackageId",
                        column: x => x.BiddingPackageId,
                        principalTable: "BiddingPackages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BiddingPackageItems_EquipmentGroups_EquipmentGroupId",
                        column: x => x.EquipmentGroupId,
                        principalTable: "EquipmentGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceivedNotes_TypeId",
                table: "GoodsReceivedNotes",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsDeliveryNotes_TypeId",
                table: "GoodsDeliveryNotes",
                column: "TypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_BiddingPackageItemId",
                table: "Equipments",
                column: "BiddingPackageItemId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageItems_BiddingPackageId",
                table: "BiddingPackageItems",
                column: "BiddingPackageId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageItems_CreatorId",
                table: "BiddingPackageItems",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageItems_DeletorId",
                table: "BiddingPackageItems",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageItems_EquipmentGroupId",
                table: "BiddingPackageItems",
                column: "EquipmentGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackageItems_UpdatorId",
                table: "BiddingPackageItems",
                column: "UpdatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackages_CreatorId",
                table: "BiddingPackages",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackages_DeletorId",
                table: "BiddingPackages",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackages_SupplierId",
                table: "BiddingPackages",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_BiddingPackages_UpdatorId",
                table: "BiddingPackages",
                column: "UpdatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_BiddingPackageItems_BiddingPackageItemId",
                table: "Equipments",
                column: "BiddingPackageItemId",
                principalTable: "BiddingPackageItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsDeliveryNotes_GoodsDeliveryNoteTypes_TypeId",
                table: "GoodsDeliveryNotes",
                column: "TypeId",
                principalTable: "GoodsDeliveryNoteTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceivedNotes_GoodsReceivedNoteTypes_TypeId",
                table: "GoodsReceivedNotes",
                column: "TypeId",
                principalTable: "GoodsReceivedNoteTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_BiddingPackageItems_BiddingPackageItemId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsDeliveryNotes_GoodsDeliveryNoteTypes_TypeId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceivedNotes_GoodsReceivedNoteTypes_TypeId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropTable(
                name: "BiddingPackageItems");

            migrationBuilder.DropTable(
                name: "ExpenseGroups");

            migrationBuilder.DropTable(
                name: "GoodsDeliveryNoteTypes");

            migrationBuilder.DropTable(
                name: "GoodsReceivedNoteTypes");

            migrationBuilder.DropTable(
                name: "BiddingPackages");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceivedNotes_TypeId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropIndex(
                name: "IX_GoodsDeliveryNotes_TypeId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_BiddingPackageItemId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationRate",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "DepreciationTimePerYear",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "DepreciationYears",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "TotalDepreciationTimes",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "MaterialGroups");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "GoodsReceivedNotes");

            migrationBuilder.DropColumn(
                name: "TypeId",
                table: "GoodsDeliveryNotes");

            migrationBuilder.DropColumn(
                name: "BiddingPackageItemId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "CodeBHYT",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "DepreciationRate",
                table: "EquipmentGroups");

            migrationBuilder.DropColumn(
                name: "DepreciationTimePerYear",
                table: "EquipmentGroups");

            migrationBuilder.DropColumn(
                name: "DepreciationYears",
                table: "EquipmentGroups");

            migrationBuilder.DropColumn(
                name: "TotalDepreciationTimes",
                table: "EquipmentGroups");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "EquipmentGroups");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "ConsumableMaterialGroups");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "Suppliers",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(15)",
                oldMaxLength: 15,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MaterialGroups",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "MaterialGroups",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "GoodsReceivedNotes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "GoodsDeliveryNotes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "EquipmentGroups",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "ConsumableMaterialGroups",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
