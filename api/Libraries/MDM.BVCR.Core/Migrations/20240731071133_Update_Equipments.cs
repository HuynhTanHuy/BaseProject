using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Update_Equipments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FormingMethodId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsageLayoutId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "EquipmentChecklists",
                columns: table => new
                {
                    EquipmentId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChecklistId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentChecklists", x => new { x.EquipmentId, x.ChecklistId });
                    table.ForeignKey(
                        name: "FK_EquipmentChecklists_Checklists_ChecklistId",
                        column: x => x.ChecklistId,
                        principalTable: "Checklists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EquipmentChecklists_Equipments_EquipmentId",
                        column: x => x.EquipmentId,
                        principalTable: "Equipments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_FormingMethodId",
                table: "Equipments",
                column: "FormingMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_ParentId",
                table: "Equipments",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_UsageLayoutId",
                table: "Equipments",
                column: "UsageLayoutId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentChecklists_ChecklistId",
                table: "EquipmentChecklists",
                column: "ChecklistId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments",
                column: "ParentId",
                principalTable: "Equipments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_FormingMethods_FormingMethodId",
                table: "Equipments",
                column: "FormingMethodId",
                principalTable: "FormingMethods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_UsageLayouts_UsageLayoutId",
                table: "Equipments",
                column: "UsageLayoutId",
                principalTable: "UsageLayouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_Equipments_ParentId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_FormingMethods_FormingMethodId",
                table: "Equipments");

            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_UsageLayouts_UsageLayoutId",
                table: "Equipments");

            migrationBuilder.DropTable(
                name: "EquipmentChecklists");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_FormingMethodId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_ParentId",
                table: "Equipments");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_UsageLayoutId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "FormingMethodId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "UsageLayoutId",
                table: "Equipments");
        }
    }
}
