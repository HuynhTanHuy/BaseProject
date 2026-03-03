using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_Bank_SupplierLegal_SupplierBankAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "From",
                table: "Suppliers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsUsing",
                table: "Suppliers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SupplierLegalId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: true,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "To",
                table: "Suppliers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "SupplierLegal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TaxCode = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierLegal", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_SupplierLegalId",
                table: "Suppliers",
                column: "SupplierLegalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_SupplierLegal_SupplierLegalId",
                table: "Suppliers",
                column: "SupplierLegalId",
                principalTable: "SupplierLegal",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_SupplierLegal_SupplierLegalId",
                table: "Suppliers");

            migrationBuilder.DropTable(
                name: "SupplierLegal");

            migrationBuilder.DropIndex(
                name: "IX_Suppliers_SupplierLegalId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "From",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "IsUsing",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "SupplierLegalId",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "To",
                table: "Suppliers");
        }
    }
}
