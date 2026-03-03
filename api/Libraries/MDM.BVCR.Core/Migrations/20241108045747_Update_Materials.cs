using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Materials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VAT",
                table: "Materials",
                newName: "VATRate");

            migrationBuilder.RenameColumn(
                name: "PriceBeforeVAT",
                table: "Materials",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "PriceAfterVAT",
                table: "Materials",
                newName: "TotalAmount");

            migrationBuilder.RenameColumn(
                name: "IsPending",
                table: "Materials",
                newName: "IsImport");

            migrationBuilder.RenameColumn(
                name: "VAT",
                table: "ConsumableMaterials",
                newName: "VATRate");

            migrationBuilder.RenameColumn(
                name: "Unit",
                table: "ConsumableMaterials",
                newName: "YearOfManufacture");

            migrationBuilder.RenameColumn(
                name: "PriceBeforeVAT",
                table: "ConsumableMaterials",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "PriceAfterVAT",
                table: "ConsumableMaterials",
                newName: "TotalAmount");

            migrationBuilder.RenameColumn(
                name: "ManufacturingCountry",
                table: "ConsumableMaterials",
                newName: "UnitOfMeasurement");

            migrationBuilder.AddColumn<string>(
                name: "BatchCode",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatchQuantity",
                table: "Materials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "BatchUnitPrice",
                table: "Materials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfManufacture",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentCode",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GoodsAmount",
                table: "Materials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InstallationFee",
                table: "Materials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PendingQuantity",
                table: "Materials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Materials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Rate",
                table: "Materials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequestCode",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestName",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specification",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "Materials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "Materials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "YearOfManufacture",
                table: "Materials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "GoodsReceivedNoteMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "GoodsDeliveryNoteMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "BatchCode",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BatchQuantity",
                table: "ConsumableMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "BatchUnitPrice",
                table: "ConsumableMaterials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "CountryOfManufacture",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DepartmentCode",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "GoodsAmount",
                table: "ConsumableMaterials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InstallationFee",
                table: "ConsumableMaterials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "InvoiceNumber",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsImport",
                table: "ConsumableMaterials",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Rate",
                table: "ConsumableMaterials",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RequestCode",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestName",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Specification",
                table: "ConsumableMaterials",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "ConsumableMaterials",
                type: "decimal(11,0)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatchCode",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "BatchQuantity",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "BatchUnitPrice",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "CountryOfManufacture",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "DepartmentCode",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "GoodsAmount",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "InstallationFee",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "PendingQuantity",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Rate",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "RequestCode",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "RequestName",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Specification",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "YearOfManufacture",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "GoodsReceivedNoteMaterials");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "GoodsDeliveryNoteMaterials");

            migrationBuilder.DropColumn(
                name: "BatchCode",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "BatchQuantity",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "BatchUnitPrice",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "CountryOfManufacture",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "DepartmentCode",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "GoodsAmount",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "InstallationFee",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "InvoiceNumber",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "IsImport",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "Rate",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "RequestCode",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "RequestName",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "Specification",
                table: "ConsumableMaterials");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "ConsumableMaterials");

            migrationBuilder.RenameColumn(
                name: "VATRate",
                table: "Materials",
                newName: "VAT");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "Materials",
                newName: "PriceBeforeVAT");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "Materials",
                newName: "PriceAfterVAT");

            migrationBuilder.RenameColumn(
                name: "IsImport",
                table: "Materials",
                newName: "IsPending");

            migrationBuilder.RenameColumn(
                name: "YearOfManufacture",
                table: "ConsumableMaterials",
                newName: "Unit");

            migrationBuilder.RenameColumn(
                name: "VATRate",
                table: "ConsumableMaterials",
                newName: "VAT");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "ConsumableMaterials",
                newName: "PriceBeforeVAT");

            migrationBuilder.RenameColumn(
                name: "UnitOfMeasurement",
                table: "ConsumableMaterials",
                newName: "ManufacturingCountry");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "ConsumableMaterials",
                newName: "PriceAfterVAT");
        }
    }
}
