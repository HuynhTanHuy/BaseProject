using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_EquipmentGroups_EquipmentTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquimentGroups_EquipmentGroupId",
                table: "Equipments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquimentGroups",
                table: "EquimentGroups");

            migrationBuilder.RenameTable(
                name: "EquimentGroups",
                newName: "EquipmentGroups");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "EquipmentTypes",
                type: "nvarchar(1)",
                maxLength: 1,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "EquipmentGroups",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentGroups",
                table: "EquipmentGroups",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentGroups_EquipmentGroupId",
                table: "Equipments",
                column: "EquipmentGroupId",
                principalTable: "EquipmentGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentGroups_EquipmentGroupId",
                table: "Equipments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentGroups",
                table: "EquipmentGroups");

            migrationBuilder.RenameTable(
                name: "EquipmentGroups",
                newName: "EquimentGroups");

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "EquipmentTypes",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1)",
                oldMaxLength: 1);

            migrationBuilder.AlterColumn<string>(
                name: "Code",
                table: "EquimentGroups",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquimentGroups",
                table: "EquimentGroups",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquimentGroups_EquipmentGroupId",
                table: "Equipments",
                column: "EquipmentGroupId",
                principalTable: "EquimentGroups",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
