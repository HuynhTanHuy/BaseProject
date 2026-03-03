using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHospital_and_Contract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "LiquidationContractDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<string>(
                name: "BankAccount",
                table: "Hospitals",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RepId",
                table: "Contracts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                unique: true,
                filter: "[ContractDetailId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_RepId",
                table: "Contracts",
                column: "RepId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contracts_Staffs_RepId",
                table: "Contracts",
                column: "RepId",
                principalTable: "Staffs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Contracts_Staffs_RepId",
                table: "Contracts");

            migrationBuilder.DropIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropIndex(
                name: "IX_Contracts_RepId",
                table: "Contracts");

            migrationBuilder.DropColumn(
                name: "BankAccount",
                table: "Hospitals");

            migrationBuilder.DropColumn(
                name: "RepId",
                table: "Contracts");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "LiquidationContractDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LiquidationContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                unique: true);
        }
    }
}
