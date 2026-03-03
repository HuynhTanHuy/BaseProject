using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MDM.BVCR.Core.Migrations
{
    /// <inheritdoc />
    public partial class update_LiquidationContract : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.DropColumn(
                name: "ContractItemId",
                table: "LiquidationContractDetails");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalLiquidationAmount",
                table: "LiquidationContracts",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "LiquidationContractDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<int>(
                name: "Quantity",
                table: "LiquidationContractDetails",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "LiquidationContractDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "LiquidationContractDetails",
                type: "decimal(18,0)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails");

            migrationBuilder.AlterColumn<decimal>(
                name: "TotalLiquidationAmount",
                table: "LiquidationContracts",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "UnitPrice",
                table: "LiquidationContractDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Quantity",
                table: "LiquidationContractDetails",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<Guid>(
                name: "ContractDetailId",
                table: "LiquidationContractDetails",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "LiquidationContractDetails",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,0)");

            migrationBuilder.AddColumn<Guid>(
                name: "ContractItemId",
                table: "LiquidationContractDetails",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddForeignKey(
                name: "FK_LiquidationContractDetails_ContractDetails_ContractDetailId",
                table: "LiquidationContractDetails",
                column: "ContractDetailId",
                principalTable: "ContractDetails",
                principalColumn: "Id");
        }
    }
}
