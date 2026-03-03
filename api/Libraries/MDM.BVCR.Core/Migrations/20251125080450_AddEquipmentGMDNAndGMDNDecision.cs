using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddEquipmentGMDNAndGMDNDecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EquipmentGroupGMDN");

            migrationBuilder.DropTable(
                name: "GMDN");

            migrationBuilder.AddColumn<Guid>(
                name: "EquipmentGMDNId",
                table: "Equipments",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GMDNDecision",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Number = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GMDNDecision", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentGMDN",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GMDNDecisionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentGMDN", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EquipmentGMDN_GMDNDecision_GMDNDecisionId",
                        column: x => x.GMDNDecisionId,
                        principalTable: "GMDNDecision",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Equipments_EquipmentGMDNId",
                table: "Equipments",
                column: "EquipmentGMDNId");

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentGMDN_GMDNDecisionId",
                table: "EquipmentGMDN",
                column: "GMDNDecisionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Equipments_EquipmentGMDN_EquipmentGMDNId",
                table: "Equipments",
                column: "EquipmentGMDNId",
                principalTable: "EquipmentGMDN",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Equipments_EquipmentGMDN_EquipmentGMDNId",
                table: "Equipments");

            migrationBuilder.DropTable(
                name: "EquipmentGMDN");

            migrationBuilder.DropTable(
                name: "GMDNDecision");

            migrationBuilder.DropIndex(
                name: "IX_Equipments_EquipmentGMDNId",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "EquipmentGMDNId",
                table: "Equipments");

            migrationBuilder.CreateTable(
                name: "GMDN",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GMDN", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EquipmentGroupGMDN",
                columns: table => new
                {
                    EquipmentGroupId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GMDNId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentGroupGMDN", x => new { x.EquipmentGroupId, x.GMDNId });
                    table.ForeignKey(
                        name: "FK_EquipmentGroupGMDN_EquipmentGroups_EquipmentGroupId",
                        column: x => x.EquipmentGroupId,
                        principalTable: "EquipmentGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EquipmentGroupGMDN_GMDN_GMDNId",
                        column: x => x.GMDNId,
                        principalTable: "GMDN",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EquipmentGroupGMDN_GMDNId",
                table: "EquipmentGroupGMDN",
                column: "GMDNId");
        }
    }
}
