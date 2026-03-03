using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class Add_Bank_And_SupplierBankAccount_Tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_SupplierLegal_SupplierLegalId",
                table: "Suppliers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SupplierLegal",
                table: "SupplierLegal");

            migrationBuilder.RenameTable(
                name: "SupplierLegal",
                newName: "SupplierLegals");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierLegalId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "SupplierLegals",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "Delete",
                table: "SupplierLegals",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "SupplierLegals",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SupplierLegals",
                table: "SupplierLegals",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Banks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EngName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Swift = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Website = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EstDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CharterCapital = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    HeadOffice = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    License = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Banks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplierBankAccounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountHolderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsUsing = table.Column<bool>(type: "bit", nullable: false),
                    SupplierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BankId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_SupplierBankAccounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SupplierBankAccounts_AspNetUsers_CreatorId",
                        column: x => x.CreatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SupplierBankAccounts_AspNetUsers_DeletorId",
                        column: x => x.DeletorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplierBankAccounts_AspNetUsers_UpdatorId",
                        column: x => x.UpdatorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SupplierBankAccounts_Banks_BankId",
                        column: x => x.BankId,
                        principalTable: "Banks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SupplierBankAccounts_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SupplierBankAccounts_BankId",
                table: "SupplierBankAccounts",
                column: "BankId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierBankAccounts_CreatorId",
                table: "SupplierBankAccounts",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierBankAccounts_DeletorId",
                table: "SupplierBankAccounts",
                column: "DeletorId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierBankAccounts_SupplierId",
                table: "SupplierBankAccounts",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SupplierBankAccounts_UpdatorId",
                table: "SupplierBankAccounts",
                column: "UpdatorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_SupplierLegals_SupplierLegalId",
                table: "Suppliers",
                column: "SupplierLegalId",
                principalTable: "SupplierLegals",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Suppliers_SupplierLegals_SupplierLegalId",
                table: "Suppliers");

            migrationBuilder.DropTable(
                name: "SupplierBankAccounts");

            migrationBuilder.DropTable(
                name: "Banks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SupplierLegals",
                table: "SupplierLegals");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "SupplierLegals");

            migrationBuilder.DropColumn(
                name: "Delete",
                table: "SupplierLegals");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "SupplierLegals");

            migrationBuilder.RenameTable(
                name: "SupplierLegals",
                newName: "SupplierLegal");

            migrationBuilder.AlterColumn<Guid>(
                name: "SupplierLegalId",
                table: "Suppliers",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_SupplierLegal",
                table: "SupplierLegal",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Suppliers_SupplierLegal_SupplierLegalId",
                table: "Suppliers",
                column: "SupplierLegalId",
                principalTable: "SupplierLegal",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
