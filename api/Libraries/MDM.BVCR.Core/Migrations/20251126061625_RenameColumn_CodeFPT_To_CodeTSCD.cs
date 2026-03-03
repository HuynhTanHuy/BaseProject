using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumn_CodeFPT_To_CodeTSCD : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CodeFPT",
                table: "Materials",
                newName: "CodeTSCD");

            migrationBuilder.RenameColumn(
                name: "CodeFPT",
                table: "Equipments",
                newName: "CodeTSCD");

            migrationBuilder.RenameColumn(
                name: "CodeFPT",
                table: "ConsumableMaterials",
                newName: "CodeTSCD");

            migrationBuilder.AddColumn<string>(
                name: "CodeTSCD",
                table: "EquipmentGroups",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodeTSCD",
                table: "EquipmentGroups");

            migrationBuilder.RenameColumn(
                name: "CodeTSCD",
                table: "Materials",
                newName: "CodeFPT");

            migrationBuilder.RenameColumn(
                name: "CodeTSCD",
                table: "Equipments",
                newName: "CodeFPT");

            migrationBuilder.RenameColumn(
                name: "CodeTSCD",
                table: "ConsumableMaterials",
                newName: "CodeFPT");
        }
    }
}
