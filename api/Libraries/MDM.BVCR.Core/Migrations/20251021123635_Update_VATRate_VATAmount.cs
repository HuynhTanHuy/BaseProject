using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_VATRate_VATAmount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VAT",
                table: "Equipments",
                newName: "VATAmount");

            migrationBuilder.RenameColumn(
                name: "VAT",
                table: "BiddingPackageItems",
                newName: "VATAmount");

            migrationBuilder.AlterColumn<decimal>(
                name: "DepreciationRate",
                table: "EquipmentGroups",
                type: "decimal(5,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(4,2)");

            migrationBuilder.AddColumn<decimal>(
                name: "VATRate",
                table: "BiddingPackageItems",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VATRate",
                table: "BiddingPackageItems");

            migrationBuilder.RenameColumn(
                name: "VATAmount",
                table: "Equipments",
                newName: "VAT");

            migrationBuilder.RenameColumn(
                name: "VATAmount",
                table: "BiddingPackageItems",
                newName: "VAT");

            migrationBuilder.AlterColumn<decimal>(
                name: "DepreciationRate",
                table: "EquipmentGroups",
                type: "decimal(4,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");
        }
    }
}
