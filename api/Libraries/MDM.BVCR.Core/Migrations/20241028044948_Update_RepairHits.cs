using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_RepairHits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_Suppliers_SupplierId",
                table: "RepairHits");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "RepairHits",
                newName: "RepairUnitId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairHits_SupplierId",
                table: "RepairHits",
                newName: "IX_RepairHits_RepairUnitId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_RepairUnits_RepairUnitId",
                table: "RepairHits",
                column: "RepairUnitId",
                principalTable: "RepairUnits",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RepairHits_RepairUnits_RepairUnitId",
                table: "RepairHits");

            migrationBuilder.RenameColumn(
                name: "RepairUnitId",
                table: "RepairHits",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_RepairHits_RepairUnitId",
                table: "RepairHits",
                newName: "IX_RepairHits_SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_RepairHits_Suppliers_SupplierId",
                table: "RepairHits",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
